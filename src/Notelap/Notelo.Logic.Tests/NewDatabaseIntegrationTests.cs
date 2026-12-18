namespace Notelo.Logic.Tests;

using Notelo.Logic.Services.Database;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Players;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public class NewDatabaseIntegrationTests
{
	[Fact]
	public async Task RevertingRecentMigrationsPreservesExistingDataAndCanBeReapplied()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		await context.Database.MigrateAsync();
		context.Players.Add(new PlayerDb { Id = 1, Name = "Ana", IsFavorite = true });
		context.Tournaments.Add(new TournamentDb { Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1) });
		context.Participations.Add(new ParticipationDb { Id = 1, TournamentId = 1, PlayerId = 1 });
		context.Rounds.Add(new RoundDb { Id = 1, TournamentId = 1, Number = 1 });
		context.RoundResults.Add(new RoundResultDb
		{
			Id = 1, TournamentId = 1, RoundId = 1, ParticipationId = 1,
			ByeType = "bye", ByePoints = 0.5m, ByeReason = "Reason", ByeWasPlayed = false
		});
		await context.SaveChangesAsync();

		await context.GetService<IMigrator>().MigrateAsync("20261215190153_TournamentNationalFederation");
		Assert.Equal("Ana", await context.Database.SqlQueryRaw<string>("SELECT Name AS Value FROM Players WHERE Id = 1").SingleAsync());
		Assert.Equal("Open", await context.Database.SqlQueryRaw<string>("SELECT Name AS Value FROM Tournaments WHERE Id = 1").SingleAsync());
		Assert.Equal(1, await context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM RoundResults WHERE Id = 1").SingleAsync());

		await context.Database.MigrateAsync();
		context.ChangeTracker.Clear();
		Assert.False((await context.Players.SingleAsync()).IsFavorite);
		var result = await context.RoundResults.SingleAsync();
		Assert.Equal(0.5m, result.ByePoints);
		Assert.Null(result.ByeReason);
		Assert.Null(result.ByeWasPlayed);
	}

	[Fact]
	public async Task NationalFederationMigrationPreservesFadaFactor()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		await context.GetService<IMigrator>().MigrateAsync("20261215184937_UniqueTournamentName");
		await context.Database.ExecuteSqlRawAsync("INSERT INTO Tournaments (Id, Name, StartDate, IsFide, IsFada, FadaKFactor) VALUES (1, 'Open', '2026-01-01', 1, 1, 25)");
		await context.Database.MigrateAsync();
		var tournament = await context.Tournaments.SingleAsync();
		Assert.Equal(FederationDb.FadaId, tournament.NationalFederationId);
		Assert.Equal(25, tournament.NationalKFactor);
		Assert.Equal(new[] { "FIDE", "FADA", "FEGAXA" }, await context.Federations.OrderBy(item => item.Id).Select(item => item.Name).ToArrayAsync());
		await context.GetService<IMigrator>().MigrateAsync("20261215184937_UniqueTournamentName");
		Assert.Equal(1, await context.Database.SqlQueryRaw<int>("SELECT IsFada AS Value FROM Tournaments").SingleAsync());
		Assert.Equal(25, await context.Database.SqlQueryRaw<int>("SELECT FadaKFactor AS Value FROM Tournaments").SingleAsync());
	}

	[Fact]
	public async Task UniqueTournamentNameMigrationPreservesExistingTournaments()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		await context.GetService<IMigrator>().MigrateAsync("20261215165524_PlayerFideKFactor");
		await context.Database.ExecuteSqlRawAsync("INSERT INTO Tournaments (Id, Name, StartDate, IsFide, IsFada) VALUES (1, 'Open', '2026-01-01', 1, 0)");
		await context.Database.MigrateAsync();
		Assert.Equal("Open", (await context.Tournaments.SingleAsync()).Name);
		Assert.False(context.Database.HasPendingModelChanges());
		await Assert.ThrowsAsync<SqliteException>(() => context.Database.ExecuteSqlRawAsync("INSERT INTO Tournaments (Id, Name, StartDate, IsFide) VALUES (2, 'open', '2026-01-01', 1)"));
		await context.GetService<IMigrator>().MigrateAsync("20261215165524_PlayerFideKFactor");
		Assert.Equal("Open", (await context.Database.SqlQueryRaw<string>("SELECT Name AS Value FROM Tournaments").SingleAsync()));
	}

	[Fact]
	public async Task PlayerFideKFactorMigrationPreservesExistingPlayers()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);

		await context.GetService<IMigrator>().MigrateAsync("20261213070239_Initial");
		await context.Database.ExecuteSqlRawAsync("INSERT INTO Players (Id, Name) VALUES (1, 'Ana')");
		await context.Database.MigrateAsync();
		context.ChangeTracker.Clear();

		var player = await context.Players.SingleAsync();
		Assert.Equal("Ana", player.Name);
		Assert.Equal(20, player.FideKFactor);
		Assert.False(context.Database.HasPendingModelChanges());
	}

	[Fact]
	public async Task PlayerFideKFactorPersistsIndependentlyOfParticipation()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		await context.Database.MigrateAsync();

		var player = new PlayerDb { Id = 1, Name = "Ana" };
		Assert.Equal(20, player.FideKFactor);
		context.Players.Add(player);
		context.Tournaments.Add(new TournamentDb { Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1) });
		context.Participations.Add(new ParticipationDb { Id = 1, TournamentId = 1, PlayerId = 1, FideKFactor = 40 });
		player.FideKFactor = 10;
		await context.SaveChangesAsync();
		context.ChangeTracker.Clear();

		Assert.Equal(10, (await context.Players.SingleAsync()).FideKFactor);
		Assert.Equal(40, (await context.Participations.SingleAsync()).FideKFactor);
	}

	[Fact]
	public async Task InitialMigrationCreatesFederationsAndSharedGame()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		await context.Database.MigrateAsync();

		Assert.Equal(new[] { "FIDE", "FADA", "FEGAXA" }, await context.Federations.OrderBy(item => item.Id).Select(item => item.Name).ToArrayAsync());
		context.Players.Add(new PlayerDb { Id = 1, Name = "Ana", BirthYear = 2000, Gender = "F", Club = "Club" });
		context.Tournaments.Add(new TournamentDb { Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1), IsFide = true, NationalFederationId = FederationDb.FadaId });
		context.Participations.AddRange(
			new ParticipationDb { Id = 1, TournamentId = 1, PlayerId = 1, FideRating = 1500, FadaRating = 1400 },
			new ParticipationDb { Id = 2, TournamentId = 1, FideRating = 0, FadaRating = 1200 });
		context.Rounds.Add(new RoundDb { Id = 1, TournamentId = 1, Number = 1 });
		context.Games.Add(new GameDb { Id = 1, RoundId = 1, Outcome = GameOutcomeEnum.FirstWin, WasPlayed = true });
		context.RoundResults.AddRange(
			new RoundResultDb { Id = 1, TournamentId = 1, RoundId = 1, ParticipationId = 1, GameId = 1, GameSide = GameSideEnum.First, FideRatingChange = 4m },
			new RoundResultDb { Id = 2, TournamentId = 1, RoundId = 1, ParticipationId = 2, GameId = 1, GameSide = GameSideEnum.Second, FideRatingChange = -4m });
		await context.SaveChangesAsync();

		Assert.Equal(2, await context.RoundResults.CountAsync(result => result.GameId == 1));
		Assert.Equal(GameOutcomeEnum.FirstWin, (await context.Games.SingleAsync()).Outcome);
		Assert.False(context.Database.HasPendingModelChanges());
	}

	[Fact]
	public async Task DeletingPlayerKeepsAnonymousParticipationAndDeletingTournamentKeepsPlayers()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Players.AddRange(new PlayerDb { Id = 1, Name = "Ana" }, new PlayerDb { Id = 2, Name = "Luis" });
			context.Tournaments.Add(new TournamentDb { Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1) });
			context.Participations.AddRange(new ParticipationDb { Id = 1, TournamentId = 1, PlayerId = 1 }, new ParticipationDb { Id = 2, TournamentId = 1, PlayerId = 2 });
			context.Rounds.Add(new RoundDb { Id = 1, TournamentId = 1, Number = 1 });
			context.Games.Add(new GameDb { Id = 1, RoundId = 1 });
			context.RoundResults.AddRange(
				new RoundResultDb { Id = 1, TournamentId = 1, RoundId = 1, ParticipationId = 1, GameId = 1, GameSide = GameSideEnum.First },
				new RoundResultDb { Id = 2, TournamentId = 1, RoundId = 1, ParticipationId = 2, GameId = 1, GameSide = GameSideEnum.Second });
			await context.SaveChangesAsync();
		}

		await using (var context = new ContextDb(options))
		{
			context.Players.Remove(await context.Players.FindAsync(1u) ?? throw new InvalidOperationException());
			await context.SaveChangesAsync();
		}

		await using (var context = new ContextDb(options))
		{
			Assert.Null((await context.Participations.FindAsync(1u))!.PlayerId);
			Assert.Equal(2, await context.RoundResults.CountAsync());
			context.Tournaments.Remove(await context.Tournaments.FindAsync(1u) ?? throw new InvalidOperationException());
			await context.SaveChangesAsync();
		}

		await using var verification = new ContextDb(options);
		Assert.Equal("Luis", (await verification.Players.SingleAsync()).Name);
		Assert.Empty(await verification.Participations.ToListAsync());
		Assert.Empty(await verification.Games.ToListAsync());
		Assert.Empty(await verification.RoundResults.ToListAsync());
	}

	[Fact]
	public async Task ConstraintsRejectDuplicateAndCrossTournamentResults()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		await context.Database.MigrateAsync();
		await context.Database.ExecuteSqlRawAsync("""
												  INSERT INTO Players (Id, Name) VALUES (1, 'Ana');
												  INSERT INTO Tournaments (Id, Name, StartDate, IsFide) VALUES (1, 'First', '2026-01-01', 0), (2, 'Second', '2026-01-01', 0);
												  INSERT INTO Participations (Id, TournamentId, PlayerId) VALUES (1, 1, 1), (2, 1, NULL), (3, 2, NULL);
												  INSERT INTO Rounds (Id, TournamentId, Number) VALUES (1, 1, 1), (2, 2, 1);
												  INSERT INTO Games (Id, RoundId) VALUES (1, 1);
												  INSERT INTO RoundResults (Id, TournamentId, RoundId, ParticipationId, GameId, GameSide) VALUES (1, 1, 1, 1, 1, 1);
												  """);

		await Assert.ThrowsAsync<SqliteException>(() => context.Database.ExecuteSqlRawAsync("INSERT INTO Participations (TournamentId, PlayerId) VALUES (1, 1)"));
		await Assert.ThrowsAsync<SqliteException>(() => context.Database.ExecuteSqlRawAsync("INSERT INTO RoundResults (TournamentId, RoundId, ParticipationId) VALUES (2, 2, 1)"));
		await Assert.ThrowsAsync<SqliteException>(() => context.Database.ExecuteSqlRawAsync("INSERT INTO RoundResults (TournamentId, RoundId, ParticipationId, GameId, GameSide) VALUES (1, 1, 2, 1, 1)"));
		await Assert.ThrowsAsync<SqliteException>(() => context.Database.ExecuteSqlRawAsync("INSERT INTO RoundResults (TournamentId, RoundId, ParticipationId, GameId) VALUES (1, 1, 2, 1)"));
		await Assert.ThrowsAsync<SqliteException>(() => context.Database.ExecuteSqlRawAsync("INSERT INTO RoundResults (TournamentId, RoundId, ParticipationId, GameId, GameSide) VALUES (2, 2, 3, 1, 2)"));
		await context.Database.ExecuteSqlRawAsync("INSERT INTO RoundResults (TournamentId, RoundId, ParticipationId, GameId, GameSide) VALUES (1, 1, 2, 1, 2)");
	}

	[Fact]
	public async Task IdentifiersRestrictFederationDeletionWithoutMergingDuplicates()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		await context.Database.MigrateAsync();
		await context.Database.ExecuteSqlRawAsync("""
												  INSERT INTO Players (Id, Name) VALUES (1, 'Ana'), (2, 'Luis');
												  INSERT INTO PlayerIdentifiers (PlayerId, FederationId, Identifier) VALUES (1, 1, '123'), (2, 1, '123');
												  """);

		await Assert.ThrowsAsync<SqliteException>(() => context.Database.ExecuteSqlRawAsync("INSERT INTO PlayerIdentifiers (PlayerId, FederationId, Identifier) VALUES (1, 1, '456')"));
		await Assert.ThrowsAsync<SqliteException>(() => context.Database.ExecuteSqlRawAsync("DELETE FROM Federations WHERE Id = 1"));
		await Assert.ThrowsAsync<SqliteException>(() => context.Database.ExecuteSqlRawAsync("INSERT INTO Federations (Name) VALUES ('fide')"));
		Assert.Equal(2, await context.PlayerIdentifiers.CountAsync());
	}

	[Fact]
	public async Task PlayerHistoryAndRequiredIdentifiersFollowTournamentSystems()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var serviceProvider = new ServiceCollection()
										  .AddDbContextFactory<ContextDb>(builder => builder.UseSqlite(connection))
										  .AddSingleton<IPlayersRepository, PlayersRepository>()
										  .BuildServiceProvider();
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Players.Add(new PlayerDb { Id = 1, Name = "Ana" });
			context.PlayerIdentifiers.Add(new PlayerIdentifierDb
										  {
											  PlayerId = 1,
											  FederationId = FederationDb.FideId,
											  Identifier = "100"
										  });
			context.Tournaments.Add(new TournamentDb
									{
										Id = 1,
										Name = "Rated Open",
										StartDate = new DateOnly(2026, 1, 1),
										IsFide = true
									});
			context.Participations.Add(new ParticipationDb
									   {
										   Id = 1,
										   TournamentId = 1,
										   PlayerId = 1,
										   FideRating = 1200
									   });
			await context.SaveChangesAsync();
		}

		var playersService = new PlayersService(serviceProvider);
		var history = await playersService.GetTournamentResumesAsync(1);
		var tournament = Assert.Single(history);
		Assert.Equal("Rated Open", tournament.Name);
		Assert.Equal(new DateOnly(2026, 1, 1), tournament.StartDate);
		Assert.True(await serviceProvider.GetRequiredService<IPlayersRepository>()
										 .IsIdentifierRequiredAsync(1, FederationDb.FideId));

		var player = await playersService.GetAsync(1);
		player.Identifiers.Clear();
		var exception = await Assert.ThrowsAsync<DbException>(() => playersService.SaveAsync(player));
		Assert.Equal(DbErrorEnum.InUse, exception.Error);
	}

	[Fact]
	public async Task PlayerRatingHistoryReturnsRecordedRatingsInChronologicalOrder()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var serviceProvider = new ServiceCollection()
										  .AddDbContextFactory<ContextDb>(builder => builder.UseSqlite(connection))
										  .AddSingleton<IPlayersRepository, PlayersRepository>()
										  .BuildServiceProvider();
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Players.AddRange(
				new PlayerDb { Id = 1, Name = "Ana" },
				new PlayerDb { Id = 2, Name = "Luis" });
			context.Tournaments.AddRange(
				new TournamentDb { Id = 1, Name = "Later", StartDate = new DateOnly(2026, 2, 1), IsFide = true, NationalFederationId = FederationDb.FadaId },
				new TournamentDb { Id = 2, Name = "Earlier", StartDate = new DateOnly(2026, 1, 1), IsFide = true, NationalFederationId = FederationDb.FadaId });
			context.Participations.AddRange(
				new ParticipationDb { Id = 1, TournamentId = 1, PlayerId = 1, FideRating = 1200 },
				new ParticipationDb { Id = 2, TournamentId = 2, PlayerId = 1, FideRating = 1100, FadaRating = 900 },
				new ParticipationDb { Id = 3, TournamentId = 2, PlayerId = 2, FideRating = 1800, FadaRating = 1700 });
			await context.SaveChangesAsync();
		}

		var history = await new PlayersService(serviceProvider).GetRatingHistoryAsync(1);

		Assert.Collection(history,
			entry =>
			{
				Assert.Equal("Earlier", entry.TournamentName);
				Assert.Equal(new DateOnly(2026, 1, 1), entry.StartDate);
				Assert.Equal(1100, entry.FideRating);
				Assert.Equal(900, entry.FadaRating);
			},
			entry =>
			{
				Assert.Equal("Later", entry.TournamentName);
				Assert.Equal(new DateOnly(2026, 2, 1), entry.StartDate);
				Assert.Equal(1200, entry.FideRating);
				Assert.Null(entry.FadaRating);
			});
	}

	[Fact]
	public async Task DeletingPlayerThroughServicePreservesAnonymousNameAndResults()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var serviceProvider = new ServiceCollection()
										  .AddDbContextFactory<ContextDb>(builder => builder.UseSqlite(connection))
										  .AddSingleton<IPlayersRepository, PlayersRepository>()
										  .BuildServiceProvider();
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Players.Add(new PlayerDb { Id = 1, Name = "Ana" });
			context.Tournaments.Add(new TournamentDb
									{
										Id = 1,
										Name = "Open",
										StartDate = new DateOnly(2026, 1, 1)
									});
			context.Participations.Add(new ParticipationDb
									   {
										   Id = 1,
										   TournamentId = 1,
										   PlayerId = 1,
										   FideRating = 1200
									   });
			context.Rounds.Add(new RoundDb { Id = 1, TournamentId = 1, Number = 1 });
			context.RoundResults.Add(new RoundResultDb
									 {
										 Id = 1,
										 TournamentId = 1,
										 RoundId = 1,
										 ParticipationId = 1,
										 FideRatingChange = 3
									 });
			await context.SaveChangesAsync();
		}

		await new PlayersService(serviceProvider).DeleteAsync(1);

		await using var verification = new ContextDb(options);
		var participation = await verification.Participations.SingleAsync();
		Assert.Null(participation.PlayerId);
		Assert.Equal("Ana", participation.AnonymousName);
		Assert.Equal(1200, participation.FideRating);
		Assert.Equal(3, (await verification.RoundResults.SingleAsync()).FideRatingChange);
	}

	[Fact]
	public async Task FideIdentifierCanBeRemovedWhenOnlyNationalTournamentUsesPlayer()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var serviceProvider = new ServiceCollection()
										  .AddDbContextFactory<ContextDb>(builder => builder.UseSqlite(connection))
										  .AddSingleton<IPlayersRepository, PlayersRepository>()
										  .BuildServiceProvider();
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Players.Add(new PlayerDb { Id = 1, Name = "Ana" });
			context.PlayerIdentifiers.Add(new PlayerIdentifierDb
										  {
											  PlayerId = 1,
											  FederationId = FederationDb.FideId,
											  Identifier = "100"
										  });
			context.Tournaments.Add(new TournamentDb
									{
										Id = 1,
										Name = "National Open",
										StartDate = new DateOnly(2026, 1, 1),
										NationalFederationId = FederationDb.FadaId
									});
			context.Participations.Add(new ParticipationDb
									   {
										   Id = 1,
										   TournamentId = 1,
										   PlayerId = 1,
										   FadaRating = 1200
									   });
			await context.SaveChangesAsync();
		}

		var playersService = new PlayersService(serviceProvider);
		var player = await playersService.GetAsync(1);
		player.Identifiers.Clear();
		await playersService.SaveAsync(player);

		var savedPlayer = await playersService.GetAsync(1);
		Assert.Empty(savedPlayer.Identifiers);
	}
}