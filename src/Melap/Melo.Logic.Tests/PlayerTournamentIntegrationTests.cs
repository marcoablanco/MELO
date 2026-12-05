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
		Assert.Equal(1u, saved.ProfileId);
		Assert.Equal(1700, saved.FideRating);
		Assert.Equal(new DateOnly(2026, 5, 23), saved.StartDate);
		Assert.Equal(1500, Assert.Single(saved.Games).OpponentFideRating);
		await chess.Received(1).GetAsync(url, cancellation.Token);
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
		item.Games.Add(new TournamentGameDb { Round = 10, Opponent = "Tenth", Result = "1" });
		item.Games.Add(new TournamentGameDb { Round = 2, Opponent = "Second", Result = "0", OpponentNationalRating = 1400 });
		item.Games.Add(new TournamentGameDb { Round = 1, Opponent = "First", Result = "1", OpponentFideRating = 1500 });

		var saved = await repository.SaveOrUpdateAsync(item);
		var loaded = await repository.GetAsync(saved.Id);
		Assert.Equal(new[] { "First", "Second", "Tenth" }, loaded.Games.Select(game => game.Opponent));
		Assert.Equal(1500, loaded.Games[0].OpponentFideRating);
		Assert.Equal(1400, loaded.Games[1].OpponentNationalRating);
		Assert.Equal(1700, loaded.FideRating);
		Assert.Equal(1600, loaded.NationalRating);
		Assert.Equal(new DateOnly(2026, 5, 23), loaded.StartDate);
		Assert.Equal(new DateOnly(2026, 5, 24), loaded.EndDate);

		var update = CreateTournament();
		update.TournamentName = "Updated";
		update.FideRating = null;
		update.Games.Add(new TournamentGameDb { Round = 1, Opponent = "New", Result = "½" });
		await repository.SaveOrUpdateAsync(update);

		loaded = await repository.GetAsync(saved.Id);
		Assert.Equal(1u, loaded.ProfileId);
		Assert.Equal("Updated", loaded.TournamentName);
		Assert.Null(loaded.FideRating);
		Assert.Equal("New", Assert.Single(loaded.Games).Opponent);
		var updatedAgain = await repository.SaveOrUpdateAsync(update);
		Assert.Equal("New", Assert.Single(updatedAgain.Games).Opponent);
		await using var verification = new ContextDb(options);
		Assert.Single(await verification.TournamentGames.ToListAsync());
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
		var update = CreateTournament();
		update.Id = saved.Id;
		update.ProfileId = null;
		update.TournamentName = "Updated";
		var updated = await repository.SaveOrUpdateAsync(update);

		Assert.Equal(saved.Id, updated.Id);
		Assert.Equal(1u, updated.ProfileId);
		update.ProfileId = 2;
		await Assert.ThrowsAsync<InvalidOperationException>(() => repository.SaveOrUpdateAsync(update));
		Assert.Equal(1u, (await repository.GetAsync(saved.Id)).ProfileId);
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
		item.Games.Add(new TournamentGameDb { Round = 1, Opponent = "Original" });
		var saved = await repository.SaveOrUpdateAsync(item);

		var invalidUpdate = CreateTournament();
		invalidUpdate.TournamentName = "Invalid update";
		invalidUpdate.Games.Add(new TournamentGameDb { Round = 1, Opponent = "First" });
		invalidUpdate.Games.Add(new TournamentGameDb { Round = 1, Opponent = "Second" });
		await Assert.ThrowsAsync<DbUpdateException>(() => repository.SaveOrUpdateAsync(invalidUpdate));

		var loaded = await repository.GetAsync(saved.Id);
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

	private static PlayerTournamentDb CreateTournament()
	{
		return new PlayerTournamentDb
		{
			ProfileId = 1,
			ChrTournamentId = "tnr123",
			ChrPlayerNumber = "1",
			TournamentName = "Open",
			PlayerName = "Alex",
			ChrUrl = "https://chess-results.com/tnr123.aspx?art=9&snr=1",
			FideRating = 1700,
			NationalRating = 1600,
			StartDate = new DateOnly(2026, 5, 23),
			EndDate = new DateOnly(2026, 5, 24),
			UpdatedAt = new DateTimeOffset(2026, 5, 24, 0, 0, 0, TimeSpan.Zero)
		};
	}
}
