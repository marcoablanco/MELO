namespace Melo.Logic.Tests;

using Melo.Logic.AppConfiguration;
using Melo.Logic.Models;
using Melo.Logic.Services.Database;
using Melo.Logic.Services.Database.Models;
using Melo.Logic.Services.Database.Repositories;
using Melo.Logic.Services.Downloads;
using Melo.Logic.Services.Tournaments;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

public class PlayerTournamentIntegrationTests
{
	[Fact]
	public async Task InitialMigrationCreatesProfilesSettingsAndPlayerTournaments()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Profiles.Add(new ProfileDb("Alex") { IsActive = true });
			context.Settings.Add(new SettingsDb { Id = 1, AnalyticsConsent = true });
			await context.SaveChangesAsync();
		}

		await using var verification = new ContextDb(options);
		Assert.Equal("Alex", Assert.Single(await verification.Profiles.ToListAsync()).Name);
		Assert.True(Assert.Single(await verification.Settings.ToListAsync()).AnalyticsConsent);
		Assert.Empty(await verification.PlayerTournaments.ToListAsync());
		Assert.False(verification.Database.HasPendingModelChanges());
	}

	[Fact]
	public async Task LinkDownloadSavesPlayerAndGamesForProfile()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Profiles.Add(new ProfileDb("Alex"));
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		var chess = Substitute.For<IChessResultsService>();
		var url = "https://chess-results.com/tnr123.aspx?art=9&snr=1";
		var downloaded = new PlayerTournamentModel("Open",
			new List<TournamentGameModel> { new TournamentGameModel(1, "Opponent", "1", 1500, 1400) },
			"Alex", 1700, 1600, new DateOnly(2026, 5, 23), new DateOnly(2026, 5, 24))
		{
			ChrTournamentId = "tnr123",
			ChrPlayerNumber = "1",
			ChrUrl = url,
			UpdatedAt = DateTimeOffset.UtcNow
		};
		using var cancellation = new CancellationTokenSource();
		chess.GetAsync(url, cancellation.Token).Returns(downloaded);
		using var services = new ServiceCollection()
			.AddSingleton(factory)
			.AddSingleton(chess)
			.AddSingleton<IPlayerTournamentRepository, PlayerTournamentRepository>()
			.BuildServiceProvider();
		var service = new TournamentService(services);

		var result = await service.GetFromLinkAsync(url, 1, cancellation.Token);

		Assert.NotNull(result.DbPlayerTournamentId);
		var repository = services.GetRequiredService<IPlayerTournamentRepository>();
		var saved = await repository.GetAsync(result.DbPlayerTournamentId.Value);
		Assert.Equal(1u, saved.DbProfileId);
		Assert.Equal(1700, saved.FideRating);
		Assert.Equal(new DateOnly(2026, 5, 23), saved.StartDate);
		Assert.Equal(1500, Assert.Single(saved.Games).OpponentFideRating);
		await chess.Received(1).GetAsync(url, cancellation.Token);
	}

	[Fact]
	public async Task OfflineSearchAndDetailUseSavedParticipations()
	{
		var firstUpdatedAt = new DateTimeOffset(2026, 5, 23, 10, 30, 0, TimeSpan.Zero);
		var secondUpdatedAt = firstUpdatedAt.AddDays(1);
		var thirdUpdatedAt = firstUpdatedAt.AddDays(2);
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Profiles.Add(new ProfileDb("Alex"));
			await context.SaveChangesAsync();
			context.PlayerTournaments.AddRange(
				new PlayerTournamentDb { ProfileId = 1, ChrTournamentId = "tnr1", ChrPlayerNumber = "1", ChrUrl = "url1", TournamentName = "First", PlayerName = "García, Álex", UpdatedAt = firstUpdatedAt },
				new PlayerTournamentDb { ChrTournamentId = "tnr2", ChrPlayerNumber = "2", ChrUrl = "url2", TournamentName = "Second", PlayerName = "García, Álex", UpdatedAt = secondUpdatedAt },
				new PlayerTournamentDb { ProfileId = 1, ChrTournamentId = "tnr3", ChrPlayerNumber = "3", ChrUrl = "url3", TournamentName = "Third", PlayerName = "García, María", UpdatedAt = thirdUpdatedAt });
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		var chess = Substitute.For<IChessResultsService>();
		using var services = new ServiceCollection()
			.AddSingleton(factory)
			.AddSingleton(chess)
			.AddSingleton<IPlayerTournamentRepository, PlayerTournamentRepository>()
			.BuildServiceProvider();
		ITournamentService service = new TournamentService(services);

		var associated = await service.SearchAsync(" GARCÍA ", "álex", false);
		var all = await service.SearchAsync("garcía", "ÁLEX", true);
		Assert.Equal("First", Assert.Single(associated).TournamentName);
		Assert.Equal(firstUpdatedAt, associated[0].UpdatedAt);
		Assert.Equal(2, all.Count);
		Assert.Equal(secondUpdatedAt, Assert.Single(all, item => item.TournamentName == "Second").UpdatedAt);
		var recent = await service.GetLastQueriesAsync(1);
		Assert.Equal(new[] { "Third", "First" }, recent.Select(item => item.TournamentName));
		Assert.Equal(thirdUpdatedAt, recent[0].UpdatedAt);
		Assert.Equal(firstUpdatedAt, recent[1].UpdatedAt);
		Assert.Equal(2, (await service.SearchAsync("garcía", "", false)).Count);
		Assert.Equal(2, (await service.SearchAsync("", "álex", true)).Count);
		Assert.Equal(2, (await service.SearchAsync("", "", false)).Count);
		Assert.Empty(await service.SearchAsync("álex", "garcía", true));
		var loaded = await service.GetAsync(associated[0].DbId);
		Assert.Equal("García, Álex", loaded.PlayerName);
		await chess.DidNotReceive().GetAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task ExplicitUpdateDownloadsSavedUrlAndReplacesTheSameTournament()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Profiles.Add(new ProfileDb("Alex"));
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		var chess = Substitute.For<IChessResultsService>();
		using var services = new ServiceCollection()
			.AddSingleton(factory)
			.AddSingleton(chess)
			.AddSingleton<IPlayerTournamentRepository, PlayerTournamentRepository>()
			.BuildServiceProvider();
		var repository = services.GetRequiredService<IPlayerTournamentRepository>();
		var original = CreateTournament();
		original.ChrUrl = "https://s2.chess-results.com/tnr123.aspx?lan=2&art=9&snr=1";
		original.Games.Add(new TournamentGameModel(1, "Original", "0"));
		var saved = await repository.SaveOrUpdateAsync(original);
		var downloaded = CreateTournament(profileId: null, tournamentName: "Updated", location: "Cádiz");
		downloaded.ChrUrl = original.ChrUrl;
		downloaded.Games.Add(new TournamentGameModel(2, "New opponent", "1"));
		using var cancellation = new CancellationTokenSource();
		chess.GetAsync(saved.ChrUrl, cancellation.Token).Returns(downloaded);
		ITournamentService service = new TournamentService(services);

		var updated = await service.UpdatePlayerTournamentAsync(saved.DbPlayerTournamentId!.Value, 1, cancellation.Token);

		Assert.Equal(saved.DbPlayerTournamentId, updated.DbPlayerTournamentId);
		Assert.Equal(1u, updated.DbProfileId);
		Assert.Equal("Updated", updated.TournamentName);
		Assert.Equal("Cádiz", updated.Location);
		Assert.Equal("New opponent", Assert.Single(updated.Games).Opponent);
		var reloaded = await repository.GetAsync(saved.DbPlayerTournamentId.Value);
		Assert.Equal("Updated", reloaded.TournamentName);
		Assert.Equal(original.ChrUrl, reloaded.ChrUrl);
		Assert.Equal("New opponent", Assert.Single(reloaded.Games).Opponent);
		await chess.Received(1).GetAsync(saved.ChrUrl, cancellation.Token);
		await using var verification = new ContextDb(options);
		Assert.Equal(1, await verification.PlayerTournaments.CountAsync());
	}

	[Fact]
	public async Task ExplicitUpdateRejectsDifferentProfileWithoutSaving()
	{
		var existing = CreateTournament(dbId: 7);
		var repository = new TestPlayerTournamentRepository(existing);
		var chess = Substitute.For<IChessResultsService>();
		using var services = new ServiceCollection().AddSingleton<IPlayerTournamentRepository>(repository).AddSingleton(chess).BuildServiceProvider();
		ITournamentService service = new TournamentService(services);

		await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdatePlayerTournamentAsync(7, 2));
		await chess.DidNotReceive().GetAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
		Assert.False(repository.Saved);
	}

	[Fact]
	public async Task ExplicitUpdateDoesNotSaveWhenDownloadFails()
	{
		var existing = CreateTournament(dbId: 7);
		var repository = new TestPlayerTournamentRepository(existing);
		var chess = Substitute.For<IChessResultsService>();
		chess.GetAsync(existing.ChrUrl, Arg.Any<CancellationToken>()).Returns(_ => Task.FromException<PlayerTournamentModel>(new HttpRequestException()));
		using var services = new ServiceCollection().AddSingleton<IPlayerTournamentRepository>(repository).AddSingleton(chess).BuildServiceProvider();
		ITournamentService service = new TournamentService(services);

		await Assert.ThrowsAsync<HttpRequestException>(() => service.UpdatePlayerTournamentAsync(7, 1));
		Assert.False(repository.Saved);
	}

	[Fact]
	public async Task SavesAndReplacesGamesInOrderWithoutChangingProfile()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Profiles.Add(new ProfileDb("Alex"));
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection().AddSingleton(factory).BuildServiceProvider();
		var repository = new PlayerTournamentRepository(services);
		var item = CreateTournament();
		item.Games.Add(new TournamentGameModel(10, "Tenth", "1"));
		item.Games.Add(new TournamentGameModel(2, "Second", "0", opponentNationalRating: 1400));
		item.Games.Add(new TournamentGameModel(1, "First", "1", opponentFideRating: 1500));

		var saved = await repository.SaveOrUpdateAsync(item);
		var loaded = await repository.GetAsync(saved.DbPlayerTournamentId!.Value);
		Assert.Equal(new[] { "First", "Second", "Tenth" }, loaded.Games.Select(game => game.Opponent));
		Assert.Equal(1500, loaded.Games[0].OpponentFideRating);
		Assert.Equal(1400, loaded.Games[1].OpponentNationalRating);
		Assert.Equal(1700, loaded.FideRating);
		Assert.Equal(1600, loaded.NationalRating);
		Assert.Equal(new DateOnly(2026, 5, 23), loaded.StartDate);
		Assert.Equal(new DateOnly(2026, 5, 24), loaded.EndDate);
		Assert.Equal("Chiclana", loaded.Location);

		var update = CreateTournament(tournamentName: "Updated", fideRating: null, location: "Cádiz");
		update.Games.Add(new TournamentGameModel(1, "New", "½"));
		await repository.SaveOrUpdateAsync(update);

		loaded = await repository.GetAsync(saved.DbPlayerTournamentId.Value);
		Assert.Equal(1u, loaded.DbProfileId);
		Assert.Equal("Updated", loaded.TournamentName);
		Assert.Null(loaded.FideRating);
		Assert.Equal("Cádiz", loaded.Location);
		Assert.Equal("New", Assert.Single(loaded.Games).Opponent);
		var updatedAgain = await repository.SaveOrUpdateAsync(update);
		Assert.Equal("New", Assert.Single(updatedAgain.Games).Opponent);
		await repository.SaveOrUpdateAsync(CreateTournament(location: null));
		Assert.Null((await repository.GetAsync(saved.DbPlayerTournamentId.Value)).Location);
		await using var verification = new ContextDb(options);
		Assert.Empty(await verification.TournamentGames.ToListAsync());
	}

	[Fact]
	public async Task UpdateByIdPreservesProfileAndRejectsDifferentProfile()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Profiles.AddRange(new ProfileDb("Alex"), new ProfileDb("Sam"));
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection().AddSingleton(factory).BuildServiceProvider();
		var repository = new PlayerTournamentRepository(services);
		var saved = await repository.SaveOrUpdateAsync(CreateTournament());
		var update = CreateTournament(dbId: saved.DbPlayerTournamentId, profileId: null, tournamentName: "Updated");
		var updated = await repository.SaveOrUpdateAsync(update);

		Assert.Equal(saved.DbPlayerTournamentId, updated.DbPlayerTournamentId);
		Assert.Equal(1u, updated.DbProfileId);
		update.DbProfileId = 2;
		await Assert.ThrowsAsync<InvalidOperationException>(() => repository.SaveOrUpdateAsync(update));
		Assert.Equal(1u, (await repository.GetAsync(saved.DbPlayerTournamentId!.Value)).DbProfileId);
	}

	[Fact]
	public async Task FailedGameReplacementRollsBackPreviousGames()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Profiles.Add(new ProfileDb("Alex"));
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection().AddSingleton(factory).BuildServiceProvider();
		var repository = new PlayerTournamentRepository(services);
		var item = CreateTournament();
		item.Games.Add(new TournamentGameModel(1, "Original", ""));
		var saved = await repository.SaveOrUpdateAsync(item);

		var invalidUpdate = CreateTournament(tournamentName: "Invalid update");
		invalidUpdate.Games.Add(new TournamentGameModel(1, "First", ""));
		invalidUpdate.Games.Add(new TournamentGameModel(1, "Second", ""));
		await Assert.ThrowsAsync<DbUpdateException>(() => repository.SaveOrUpdateAsync(invalidUpdate));

		var loaded = await repository.GetAsync(saved.DbPlayerTournamentId!.Value);
		Assert.Equal("Open", loaded.TournamentName);
		Assert.Equal("Original", Assert.Single(loaded.Games).Opponent);
	}

	[Fact]
	public void InitAppLogicRegistersTournamentService()
	{
		using var services = new ServiceCollection().AddLogging().InitAppLogic("tournaments-test.db")
													.BuildServiceProvider();
		Assert.NotNull(services.GetRequiredService<ITournamentService>());
	}

	private static PlayerTournamentModel CreateTournament(uint? dbId = null, uint? profileId = 1, string tournamentName = "Open", int? fideRating = 1700, string? location = "Chiclana")
	{
		return new PlayerTournamentModel(tournamentName, new List<TournamentGameModel>(), "Alex", fideRating, 1600, new DateOnly(2026, 5, 23), new DateOnly(2026, 5, 24), dbId, profileId, "tnr123", "1", "https://chess-results.com/tnr123.aspx?art=9&snr=1", new DateTimeOffset(2026, 5, 24, 0, 0, 0, TimeSpan.Zero), location);
	}

	private class TestPlayerTournamentRepository : IPlayerTournamentRepository
	{
		private readonly PlayerTournamentModel existing;

		public TestPlayerTournamentRepository(PlayerTournamentModel existing)
		{
			this.existing = existing;
		}

		public bool Saved { get; private set; }

		public Task<PlayerTournamentModel> GetAsync(uint id)
		{
			if (existing.DbPlayerTournamentId != id)
				throw new InvalidOperationException("Player tournament not found.");
			return Task.FromResult(existing);
		}

		public Task<List<ResumePlayerTournamentModel>> GetLastQueriesAsync(uint profileId, int quantity)
		{
			throw new NotSupportedException();
		}

		public Task<List<ResumePlayerTournamentModel>> SearchAsync(string lastName, string firstName, bool includeUnassociated)
		{
			throw new NotSupportedException();
		}

		public Task<PlayerTournamentModel> SaveOrUpdateAsync(PlayerTournamentModel tournament)
		{
			Saved = true;
			return Task.FromResult(tournament);
		}
	}
}
