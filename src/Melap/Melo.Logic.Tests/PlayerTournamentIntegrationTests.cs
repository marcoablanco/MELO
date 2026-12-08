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
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

public class PlayerTournamentIntegrationTests
{
	[Fact]
	public async Task ReplacingPlayerRequiresConfirmationAndPreservesPreviousGames()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.EnsureCreatedAsync();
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
		original.AddGame(new TournamentGameModel(original, 1, "Opponent", GameResultModel.Win)
		{
			NationalRatingChange = 4m
		});
		var saved = await repository.SaveOrUpdateAsync(original);
		var replacement = CreateTournament(profileId: null);
		replacement.ChrPlayerNumber = "2";
		replacement.AddGame(new TournamentGameModel(replacement, 1, "Other opponent", GameResultModel.Draw));
		chess.GetAsync("link", Arg.Any<CancellationToken>()).Returns(replacement);
		var service = new TournamentService(services);

		var conflict = await Assert.ThrowsAsync<PlayerTournamentConflictException>(() => service.GetFromLinkAsync("link", 1));
		Assert.Equal(saved.DbPlayerTournamentId, conflict.Existing.DbPlayerTournamentId);
		Assert.Equal(1u, (await repository.GetAsync(saved.DbPlayerTournamentId!.Value)).DbProfileId);
		Assert.Single(await repository.SearchAsync("", "", true));

		var result = await service.ReplacePlayerAsync(conflict.Replacement, conflict.Existing.DbPlayerTournamentId!.Value);

		Assert.Equal(1u, result.DbProfileId);
		Assert.Equal("2", result.ChrPlayerNumber);
		var previous = await repository.GetAsync(saved.DbPlayerTournamentId.Value);
		Assert.Null(previous.DbProfileId);
		Assert.Equal(4m, Assert.Single(previous.Games).NationalRatingChange);
		Assert.Equal(result.DbPlayerTournamentId, Assert.Single(await repository.GetLastQueriesAsync(1, 5)).DbId);
	}

	[Fact]
	public async Task ReplacementFailureKeepsOriginalAssociation()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.EnsureCreatedAsync();
			context.Profiles.AddRange(new ProfileDb("Alex"), new ProfileDb("Sam"));
			await context.SaveChangesAsync();
		}
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection().AddSingleton(factory).BuildServiceProvider();
		var repository = new PlayerTournamentRepository(services);
		var original = await repository.SaveOrUpdateAsync(CreateTournament());
		var other = CreateTournament(profileId: 2);
		other.ChrPlayerNumber = "2";
		await repository.SaveOrUpdateAsync(other);
		var replacement = CreateTournament();
		replacement.ChrPlayerNumber = "2";

		await Assert.ThrowsAsync<InvalidOperationException>(() => repository.SaveOrUpdateAsync(replacement, original.DbPlayerTournamentId));
		Assert.Equal(1u, (await repository.GetAsync(original.DbPlayerTournamentId!.Value)).DbProfileId);
	}

	[Fact]
	public async Task RefreshPreservesCachedChangesForUnchangedGamesAndShowsPartialTotal()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.EnsureCreatedAsync();
			context.Profiles.Add(new ProfileDb("Alex"));
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection().AddSingleton(factory).BuildServiceProvider();
		var repository = new PlayerTournamentRepository(services);
		var original = CreateTournament();
		original.AddGame(new TournamentGameModel(original, 1, "First", GameResultModel.Win, opponentNationalRating: 1500, fideRatingChange: 2m)
		{
			NationalRatingChange = 4.25m
		});
		original.AddGame(new TournamentGameModel(original, 2, "Second", GameResultModel.Draw, opponentNationalRating: 1500)
		{
			NationalRatingChange = 0m
		});
		original.AddGame(new TournamentGameModel(original, 3, "Third", GameResultModel.Win, opponentNationalRating: 1500)
		{
			NationalRatingChange = 3m
		});
		var saved = await repository.SaveOrUpdateAsync(original);
		var downloaded = CreateTournament();
		downloaded.AddGame(new TournamentGameModel(downloaded, 1, "First", GameResultModel.Win, opponentNationalRating: 1500));
		downloaded.AddGame(new TournamentGameModel(downloaded, 2, "Second", GameResultModel.Draw, opponentNationalRating: 1500));
		downloaded.AddGame(new TournamentGameModel(downloaded, 3, "Third", GameResultModel.Loss, opponentNationalRating: 1500));
		downloaded.AddGame(new TournamentGameModel(downloaded, 4, "Fourth", GameResultModel.Win, opponentNationalRating: 1500));

		await repository.SaveOrUpdateAsync(downloaded);

		var loaded = await repository.GetAsync(saved.DbPlayerTournamentId!.Value);
		Assert.Equal(4.25m, loaded.Games[0].NationalRatingChange);
		Assert.Equal(2m, loaded.Games[0].FideRatingChange);
		Assert.Equal(0m, loaded.Games[1].NationalRatingChange);
		Assert.Null(loaded.Games[2].NationalRatingChange);
		Assert.Null(loaded.Games[3].NationalRatingChange);
		var summary = Assert.Single(await repository.GetLastQueriesAsync(1, 5));
		Assert.Equal(4.25m, summary.EloNational!.Value.Value);
		var search = Assert.Single(await repository.SearchAsync("", "", true));
		Assert.Equal(4.25m, search.EloNational!.Value.Value);
	}

	[Fact]
	public async Task RemovingPlayerTournamentTotalPreservesGameChanges()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		var migrator = context.GetService<IMigrator>();
		await migrator.MigrateAsync("20261207224242_GameRatingChanges");
		await context.Database.ExecuteSqlRawAsync("""
			INSERT INTO "Tournaments" ("Id", "ChrTournamentId", "TournamentName") VALUES (1, 'tnr1', 'Open');
			INSERT INTO "PlayerTournaments" ("Id", "TournamentId", "ChrPlayerNumber", "PlayerName", "ChrUrl", "UpdatedAt", "FideRatingChange", "NationalRatingChange")
			VALUES (1, 1, '1', 'Alex', 'url', 1, '4.5', '12.5');
			INSERT INTO "TournamentGames" ("PlayerTournamentId", "Round", "Opponent", "Result", "FideRatingChange", "NationalRatingChange")
			VALUES (1, 1, 'Opponent', 1, '2.5', '7.5');
			""");

		await migrator.MigrateAsync();
		var playerTournament = await context.PlayerTournaments.Include(item => item.Games).SingleAsync();
		Assert.Equal(4.5m, playerTournament.FideRatingChange);
		Assert.Equal(2.5m, Assert.Single(playerTournament.Games).FideRatingChange);
		Assert.Equal(7.5m, playerTournament.Games[0].NationalRatingChange);
		Assert.False(context.Database.HasPendingModelChanges());

		await migrator.MigrateAsync("20261207224242_GameRatingChanges");
		await using var command = connection.CreateCommand();
		command.CommandText = "SELECT \"NationalRatingChange\" FROM \"PlayerTournaments\"";
		Assert.Equal(DBNull.Value, await command.ExecuteScalarAsync());
	}

	[Fact]
	public async Task MigratesGameResultsAndPreservesUnplayedGames()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		var migrator = context.GetService<IMigrator>();
		await migrator.MigrateAsync("20261207175853_TournamentTimeControl");
		await context.Database.ExecuteSqlRawAsync("""
			INSERT INTO "Tournaments" ("Id", "ChrTournamentId", "TournamentName") VALUES (1, 'tnr1', 'Open');
			INSERT INTO "PlayerTournaments" ("Id", "TournamentId", "ChrPlayerNumber", "PlayerName", "ChrUrl", "UpdatedAt")
			VALUES (1, 1, '1', 'Alex', 'url', 1);
			INSERT INTO "TournamentGames" ("PlayerTournamentId", "Round", "Opponent", "Result")
			VALUES (1, 1, 'A', '1'), (1, 2, 'B', '½'), (1, 3, 'C', '0'), (1, 4, '', '- ½');
			""");

		await migrator.MigrateAsync();
		var games = await context.TournamentGames.OrderBy(game => game.Round).ToListAsync();
		Assert.Equal(new GameResultDb?[] { GameResultDb.Win, GameResultDb.Draw, GameResultDb.Loss, null },
			games.Select(game => game.Result));
		Assert.False(context.Database.HasPendingModelChanges());

		await migrator.MigrateAsync("20261207175853_TournamentTimeControl");
		await using var command = connection.CreateCommand();
		command.CommandText = "SELECT \"Result\" FROM \"TournamentGames\" ORDER BY \"Round\"";
		await using var reader = await command.ExecuteReaderAsync();
		foreach (var expected in new[] { "1", "½", "0", "" })
		{
			Assert.True(await reader.ReadAsync());
			Assert.Equal(expected, reader.GetString(0));
		}
	}

	[Fact]
	public async Task MigrationRejectsUnrecognizedGameResults()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		var migrator = context.GetService<IMigrator>();
		await migrator.MigrateAsync("20261207175853_TournamentTimeControl");
		await context.Database.ExecuteSqlRawAsync("""
			INSERT INTO "Tournaments" ("Id", "ChrTournamentId", "TournamentName") VALUES (1, 'tnr1', 'Open');
			INSERT INTO "PlayerTournaments" ("Id", "TournamentId", "ChrPlayerNumber", "PlayerName", "ChrUrl", "UpdatedAt")
			VALUES (1, 1, '1', 'Alex', 'url', 1);
			INSERT INTO "TournamentGames" ("PlayerTournamentId", "Round", "Opponent", "Result")
			VALUES (1, 1, 'A', 'unknown');
			""");

		var error = await Assert.ThrowsAsync<SqliteException>(() => migrator.MigrateAsync());
		Assert.Contains("Unrecognized TournamentGames.Result", error.Message);
	}

	[Fact]
	public async Task MigratesAndPersistsTournamentTimeControl()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			var migrator = context.GetService<IMigrator>();
			await migrator.MigrateAsync("20261207121312_TournamentRatings");
			await context.Database.ExecuteSqlRawAsync("""
				INSERT INTO "Tournaments" ("ChrTournamentId", "TournamentName", "IsFide")
				VALUES ('tnr1', 'Open', 1);
				""");
			await migrator.MigrateAsync();

			var tournament = await context.Tournaments.SingleAsync();
			Assert.Equal("Open", tournament.TournamentName);
			Assert.True(tournament.IsFide);
			Assert.Null(tournament.GameDuration);
			Assert.Null(tournament.GameIncrement);
			Assert.Null(tournament.NationalKFactor);
			tournament.GameDuration = TimeSpan.FromMinutes(90);
			tournament.GameIncrement = TimeSpan.FromSeconds(30);
			tournament.NationalKFactor = 20;
			await context.SaveChangesAsync();
		}

		await using (var verification = new ContextDb(options))
		{
			var tournament = await verification.Tournaments.SingleAsync();
			Assert.Equal(TimeSpan.FromMinutes(90), tournament.GameDuration);
			Assert.Equal(TimeSpan.FromSeconds(30), tournament.GameIncrement);
			Assert.Equal(20, tournament.NationalKFactor);
			Assert.False(verification.Database.HasPendingModelChanges());
			await verification.GetService<IMigrator>().MigrateAsync("20261207121312_TournamentRatings");
			await verification.GetService<IMigrator>().MigrateAsync();
		}

		await using var restored = new ContextDb(options);
		var restoredTournament = await restored.Tournaments.SingleAsync();
		Assert.Equal("Open", restoredTournament.TournamentName);
		Assert.True(restoredTournament.IsFide);
		Assert.Null(restoredTournament.GameDuration);
		Assert.Null(restoredTournament.GameIncrement);
		Assert.Null(restoredTournament.NationalKFactor);
	}

	[Fact]
	public async Task MigratesExistingParticipationsToSharedTournament()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		var migrator = context.GetService<IMigrator>();
		await migrator.MigrateAsync("20261205203938_Initial");
		await context.Database.ExecuteSqlRawAsync("""
			INSERT INTO "PlayerTournaments" ("ChrTournamentId", "ChrPlayerNumber", "TournamentName", "PlayerName", "ChrUrl", "UpdatedAt")
			VALUES ('tnr1', '1', 'Old name', 'Alex', 'url1', 1),
			       ('tnr1', '2', 'New name', 'Sam', 'url2', 2);
			INSERT INTO "TournamentGames" ("PlayerTournamentId", "Round", "Opponent", "Result")
			VALUES (1, 1, 'Opponent', '1');
			""");

		await migrator.MigrateAsync();

		var players = await context.PlayerTournaments.Include(item => item.Tournament).OrderBy(item => item.Id).ToListAsync();
		Assert.Equal(2, players.Count);
		Assert.Equal(players[0].TournamentId, players[1].TournamentId);
		Assert.Equal("tnr1", players[0].Tournament.ChrTournamentId);
		Assert.Equal("New name", players[0].Tournament.TournamentName);
		Assert.Null(players[0].Tournament.IsFide);
		Assert.Null(players[0].FideRatingChange);
		var existingGame = await context.TournamentGames.SingleAsync();
		Assert.Null(existingGame.FideRatingChange);
		Assert.Null(existingGame.NationalRatingChange);

		await migrator.MigrateAsync("20261205203938_Initial");
		await using (var command = connection.CreateCommand())
		{
			command.CommandText = "SELECT \"ChrTournamentId\", \"TournamentName\" FROM \"PlayerTournaments\" ORDER BY \"Id\"";
			await using var reader = await command.ExecuteReaderAsync();
			Assert.True(await reader.ReadAsync());
			Assert.Equal("tnr1", reader.GetString(0));
			Assert.Equal("New name", reader.GetString(1));
			Assert.True(await reader.ReadAsync());
			Assert.Equal("tnr1", reader.GetString(0));
			Assert.Equal("New name", reader.GetString(1));
		}

		await migrator.MigrateAsync();
		Assert.Equal(1, await context.TournamentGames.CountAsync());
		await using var pragma = connection.CreateCommand();
		pragma.CommandText = "PRAGMA foreign_keys";
		Assert.Equal(1L, await pragma.ExecuteScalarAsync());
	}

	[Fact]
	public async Task SummaryReadsRatingsAndSharesFideStatusAcrossTournament()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Profiles.Add(new ProfileDb("Alex"));
			var tournament = new TournamentDb { ChrTournamentId = "tnr1", TournamentName = "Open" };
			context.PlayerTournaments.AddRange(
				new PlayerTournamentDb { ProfileId = 1, Tournament = tournament, ChrPlayerNumber = "1", ChrUrl = "url1", PlayerName = "Alex", UpdatedAt = DateTimeOffset.UtcNow, FideRating = 1700, NationalRating = 1600, FideRatingChange = 20.8m },
				new PlayerTournamentDb { Tournament = tournament, ChrPlayerNumber = "2", ChrUrl = "url2", PlayerName = "Sam", UpdatedAt = DateTimeOffset.UtcNow, FideRating = 1800, FideRatingChange = -16.125m });
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection()
			.AddSingleton(factory)
			.AddSingleton<IPlayerTournamentRepository, PlayerTournamentRepository>()
			.AddSingleton(Substitute.For<IChessResultsService>())
			.BuildServiceProvider();
		ITournamentService service = new TournamentService(services);

		var initial = await service.SearchAsync("", "", true);
		Assert.All(initial, item => Assert.Null(item.IsFide));
		var alex = Assert.Single(initial, item => item.PlayerName == "Alex");
		var sam = Assert.Single(initial, item => item.PlayerName == "Sam");
		Assert.Equal(new KeyValuePair<int, decimal?>(1700, 20.8m), alex.EloFide);
		Assert.Equal(new KeyValuePair<int, decimal?>(1600, null), alex.EloNational);
		Assert.Equal(new KeyValuePair<int, decimal?>(1800, -16.125m), sam.EloFide);
		Assert.Null(sam.EloNational);

		await service.SetTournamentIsFideAsync(alex.DbId, false);
		Assert.All(await service.SearchAsync("", "", true), item => Assert.False(item.IsFide));
		Assert.False(Assert.Single(await service.GetLastQueriesAsync(1)).IsFide);
		await service.SetTournamentIsFideAsync(sam.DbId, true);
		Assert.All(await service.SearchAsync("", "", true), item => Assert.True(item.IsFide));
		await service.SetTournamentIsFideAsync(alex.DbId, null);
		Assert.All(await service.SearchAsync("", "", true), item => Assert.Null(item.IsFide));
	}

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
			"Alex", 1700, 1600, new DateOnly(2026, 5, 23), new DateOnly(2026, 5, 24))
		{
			ChrTournamentId = "tnr123",
			ChrPlayerNumber = "1",
			ChrUrl = url,
			UpdatedAt = DateTimeOffset.UtcNow
		};
		downloaded.AddGame(new TournamentGameModel(downloaded, 1, "Opponent", GameResultModel.Win, 1500, 1400));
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
				new PlayerTournamentDb { ProfileId = 1, Tournament = new TournamentDb { ChrTournamentId = "tnr1", TournamentName = "First" }, ChrPlayerNumber = "1", ChrUrl = "url1", PlayerName = "García, Álex", UpdatedAt = firstUpdatedAt },
				new PlayerTournamentDb { Tournament = new TournamentDb { ChrTournamentId = "tnr2", TournamentName = "Second" }, ChrPlayerNumber = "2", ChrUrl = "url2", PlayerName = "García, Álex", UpdatedAt = secondUpdatedAt },
				new PlayerTournamentDb { ProfileId = 1, Tournament = new TournamentDb { ChrTournamentId = "tnr3", TournamentName = "Third" }, ChrPlayerNumber = "3", ChrUrl = "url3", PlayerName = "García, María", UpdatedAt = thirdUpdatedAt });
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
		original.GameDuration = TimeSpan.FromMinutes(8);
		original.GameIncrement = TimeSpan.FromSeconds(3);
		original.ChrUrl = "https://s2.chess-results.com/tnr123.aspx?lan=2&art=9&snr=1";
		original.FideRatingChange = 4.5m;
		original.AddGame(new TournamentGameModel(original, 1, "Original", GameResultModel.Loss));
		var saved = await repository.SaveOrUpdateAsync(original);
		Assert.Equal(original.GameDuration, saved.GameDuration);
		Assert.Equal(original.GameIncrement, saved.GameIncrement);
		await repository.SetTournamentIsFideAsync(saved.DbPlayerTournamentId!.Value, false);
		var downloaded = CreateTournament(profileId: null, tournamentName: "Updated", location: "Cádiz");
		downloaded.GameDuration = TimeSpan.FromMinutes(15);
		downloaded.GameIncrement = TimeSpan.FromSeconds(10);
		downloaded.ChrUrl = original.ChrUrl;
		downloaded.FideRatingChange = -16.125m;
		downloaded.AddGame(new TournamentGameModel(downloaded, 2, "New opponent", GameResultModel.Win));
		using var cancellation = new CancellationTokenSource();
		chess.GetAsync(saved.ChrUrl, cancellation.Token).Returns(downloaded);
		ITournamentService service = new TournamentService(services);

		var updated = await service.UpdatePlayerTournamentAsync(saved.DbPlayerTournamentId!.Value, 1, cancellation.Token);

		Assert.Equal(saved.DbPlayerTournamentId, updated.DbPlayerTournamentId);
		Assert.Equal(1u, updated.DbProfileId);
		Assert.Equal("Updated", updated.TournamentName);
		Assert.Equal("Cádiz", updated.Location);
		Assert.Equal(downloaded.GameDuration, updated.GameDuration);
		Assert.Equal(downloaded.GameIncrement, updated.GameIncrement);
		Assert.Equal("New opponent", Assert.Single(updated.Games).Opponent);
		var reloaded = await repository.GetAsync(saved.DbPlayerTournamentId.Value);
		Assert.Equal("Updated", reloaded.TournamentName);
		Assert.Equal(original.ChrUrl, reloaded.ChrUrl);
		Assert.Equal("New opponent", Assert.Single(reloaded.Games).Opponent);
		Assert.Equal(-16.125m, reloaded.FideRatingChange);
		Assert.Equal(downloaded.GameDuration, reloaded.GameDuration);
		Assert.Equal(downloaded.GameIncrement, reloaded.GameIncrement);
		var summary = Assert.Single(await service.GetLastQueriesAsync(1));
		Assert.False(summary.IsFide);
		Assert.Equal(-16.125m, summary.EloFide!.Value.Value);
		await chess.Received(1).GetAsync(saved.ChrUrl, cancellation.Token);
		await using var verification = new ContextDb(options);
		Assert.Equal(1, await verification.PlayerTournaments.CountAsync());

		var secondPlayer = CreateTournament(profileId: null);
		secondPlayer.ChrPlayerNumber = "2";
		secondPlayer.GameDuration = TimeSpan.FromMinutes(30);
		secondPlayer.GameIncrement = TimeSpan.FromSeconds(5);
		await repository.SaveOrUpdateAsync(secondPlayer);
		reloaded = await repository.GetAsync(saved.DbPlayerTournamentId.Value);
		Assert.Equal(secondPlayer.GameDuration, reloaded.GameDuration);
		Assert.Equal(secondPlayer.GameIncrement, reloaded.GameIncrement);

		await service.SetTimeControlAsync(saved.DbPlayerTournamentId.Value, TimeSpan.FromMinutes(8), TimeSpan.FromSeconds(3));
		secondPlayer.GameDuration = null;
		secondPlayer.GameIncrement = null;
		await repository.SaveOrUpdateAsync(secondPlayer);
		reloaded = await repository.GetAsync(saved.DbPlayerTournamentId.Value);
		Assert.Equal(TimeSpan.FromMinutes(8), reloaded.GameDuration);
		Assert.Equal(TimeSpan.FromSeconds(3), reloaded.GameIncrement);
		Assert.False(Assert.Single(await service.GetLastQueriesAsync(1)).IsFide);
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
		item.AddGame(new TournamentGameModel(item, 10, "Tenth", GameResultModel.Win));
		item.AddGame(new TournamentGameModel(item, 2, "Second", GameResultModel.Loss, opponentNationalRating: 1400));
		item.AddGame(new TournamentGameModel(item, 1, "First", GameResultModel.Win, opponentFideRating: 1500, fideRatingChange: 1.25m)
		{
			NationalRatingChange = -2.5m
		});

		var saved = await repository.SaveOrUpdateAsync(item);
		var loaded = await repository.GetAsync(saved.DbPlayerTournamentId!.Value);
		Assert.Equal(new[] { "First", "Second", "Tenth" }, loaded.Games.Select(game => game.Opponent));
		Assert.Equal(1500, loaded.Games[0].OpponentFideRating);
		Assert.Same(loaded, loaded.Games[0].PlayerTournament);
		Assert.Equal(1700, loaded.Games[0].PlayerTournament.FideRating);
		Assert.Equal(1.25m, loaded.Games[0].FideRatingChange);
		Assert.Equal(-2.5m, loaded.Games[0].NationalRatingChange);
		Assert.Equal(1400, loaded.Games[1].OpponentNationalRating);
		Assert.Equal(1700, loaded.FideRating);
		Assert.Equal(1600, loaded.NationalRating);
		Assert.Equal(new DateOnly(2026, 5, 23), loaded.StartDate);
		Assert.Equal(new DateOnly(2026, 5, 24), loaded.EndDate);
		Assert.Equal("Chiclana", loaded.Location);

		var update = CreateTournament(tournamentName: "Updated", fideRating: null, location: "Cádiz");
		update.AddGame(new TournamentGameModel(update, 1, "New", GameResultModel.Draw, fideRatingChange: 0m)
		{
			NationalRatingChange = 3.75m
		});
		await repository.SaveOrUpdateAsync(update);

		loaded = await repository.GetAsync(saved.DbPlayerTournamentId.Value);
		Assert.Equal(1u, loaded.DbProfileId);
		Assert.Equal("Updated", loaded.TournamentName);
		Assert.Null(loaded.FideRating);
		Assert.Equal("Cádiz", loaded.Location);
		Assert.Equal("New", Assert.Single(loaded.Games).Opponent);
		Assert.Same(loaded, loaded.Games[0].PlayerTournament);
		Assert.Equal(0m, loaded.Games[0].FideRatingChange);
		Assert.Equal(3.75m, loaded.Games[0].NationalRatingChange);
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
		item.AddGame(new TournamentGameModel(item, 1, "Original", null));
		var saved = await repository.SaveOrUpdateAsync(item);

		var invalidUpdate = CreateTournament(tournamentName: "Invalid update");
		invalidUpdate.AddGame(new TournamentGameModel(invalidUpdate, 1, "First", null));
		invalidUpdate.AddGame(new TournamentGameModel(invalidUpdate, 1, "Second", null));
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
		return new PlayerTournamentModel(tournamentName, "Alex", fideRating, 1600, new DateOnly(2026, 5, 23), new DateOnly(2026, 5, 24), dbId, profileId, "tnr123", "1", "https://chess-results.com/tnr123.aspx?art=9&snr=1", new DateTimeOffset(2026, 5, 24, 0, 0, 0, TimeSpan.Zero), location);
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

		public Task SetTournamentIsFideAsync(uint playerTournamentId, bool? isFide)
		{
			throw new NotSupportedException();
		}

		public Task SetTimeControlAsync(uint playerTournamentId, TimeSpan gameDuration, TimeSpan gameIncrement)
		{
			throw new NotSupportedException();
		}

		public Task SaveNationalRatingChangesAsync(List<TournamentGameModel> games)
		{
			throw new NotSupportedException();
		}

		public Task<PlayerTournamentModel?> GetForProfileAsync(string tournamentId, uint profileId)
		{
			return Task.FromResult<PlayerTournamentModel?>(null);
		}

		public Task<PlayerTournamentModel> SaveOrUpdateAsync(PlayerTournamentModel tournament, uint? replacedPlayerTournamentId = null)
		{
			Saved = true;
			return Task.FromResult(tournament);
		}
	}
}
