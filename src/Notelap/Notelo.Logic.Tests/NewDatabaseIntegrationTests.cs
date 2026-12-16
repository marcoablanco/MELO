namespace Notelo.Logic.Tests;

using Notelo.Logic.Services.Database;
using Notelo.Logic.Services.Database.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Xunit;

public class NewDatabaseIntegrationTests
{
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
}
