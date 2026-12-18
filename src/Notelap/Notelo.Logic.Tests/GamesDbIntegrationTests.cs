namespace Notelo.Logic.Tests;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using Xunit;
using Outcome = Notelo.Logic.Models.MatchOutcomeEnum;

public class GamesDbIntegrationTests
{
	[Fact]
	public async Task ParticipationChangesInvalidateOnlyAffectedRatings()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		uint tournamentId;
		uint participantId;
		uint gameId;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			var tournament = new TournamentDb { Name = "Open", StartDate = new DateOnly(2026, 1, 1), IsFide = true };
			context.Tournaments.Add(tournament);
			await context.SaveChangesAsync();
			tournamentId = tournament.Id;
			var round = new RoundDb { TournamentId = tournamentId, Number = 1 };
			var first = new ParticipationDb { TournamentId = tournamentId, AnonymousName = "First", FideRating = 1500, FadaRating = 1400, FideKFactor = 20, FadaKFactor = 30 };
			var second = new ParticipationDb { TournamentId = tournamentId, AnonymousName = "Second", FideRating = 1600, FadaRating = 1500 };
			context.Rounds.Add(round);
			context.Participations.AddRange(first, second);
			await context.SaveChangesAsync();
			participantId = first.Id;
			var game = new GameDb { RoundId = round.Id };
			context.Games.Add(game);
			await context.SaveChangesAsync();
			gameId = game.Id;
			context.RoundResults.AddRange(
				new RoundResultDb { TournamentId = tournamentId, RoundId = round.Id, GameId = gameId, ParticipationId = first.Id, GameSide = GameSideEnum.First, FideRatingChange = 1, FadaRatingChange = 2 },
				new RoundResultDb { TournamentId = tournamentId, RoundId = round.Id, GameId = gameId, ParticipationId = second.Id, GameSide = GameSideEnum.Second, FideRatingChange = -1, FadaRatingChange = -2 });
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection().AddSingleton(factory).BuildServiceProvider();
		var repository = new TournamentParticipationsRepository(services);
		var participation = (await repository.GetAsync(tournamentId, participantId))!;
		participation.FideKFactor = 40;
		await repository.SaveAsync(participation);
		await using (var context = new ContextDb(options))
		{
			var results = await context.RoundResults.Where(result => result.GameId == gameId).OrderBy(result => result.ParticipationId).ToListAsync();
			Assert.Null(results[0].FideRatingChange);
			Assert.Equal(-1m, results[1].FideRatingChange);
			Assert.Equal(2m, results[0].FadaRatingChange);
			Assert.Equal(-2m, results[1].FadaRatingChange);
		}

		participation.FadaRating = 1450;
		await repository.SaveAsync(participation);
		await using (var context = new ContextDb(options))
		{
			var results = await context.RoundResults.Where(result => result.GameId == gameId).OrderBy(result => result.ParticipationId).ToListAsync();
			Assert.Null(results[0].FadaRatingChange);
			Assert.Null(results[1].FadaRatingChange);
			Assert.Equal(-1m, results[1].FideRatingChange);
			results[0].FideRatingChange = 1m;
			results[0].FadaRatingChange = 2m;
			results[1].FadaRatingChange = -2m;
			await context.SaveChangesAsync();
		}

		participation.FideRating = 1550;
		await repository.SaveAsync(participation);
		await using (var context = new ContextDb(options))
		{
			var results = await context.RoundResults.Where(result => result.GameId == gameId).OrderBy(result => result.ParticipationId).ToListAsync();
			Assert.Null(results[0].FideRatingChange);
			Assert.Null(results[1].FideRatingChange);
			Assert.Null(results[0].FadaRatingChange);
			Assert.Null(results[1].FadaRatingChange);
		}
	}

	[Fact]
	public async Task RejectsMissingGamesResultsAndIdentifiers()
	{
		using var services = new ServiceCollection()
			.AddSingleton(Substitute.For<IDbContextFactory<ContextDb>>())
			.AddSingleton<IGamesRepository, GamesRepository>()
			.AddSingleton<IRoundResultsWithoutOpponentRepository, RoundResultsWithoutOpponentRepository>()
			.AddSingleton(Substitute.For<IRoundsService>())
			.BuildServiceProvider();
		var gamesService = new GamesService(services);
		var resultsService = new RoundResultsWithoutOpponentService(services);
		var game = new GameModel { TournamentId = 1, RoundId = 2, FirstParticipationId = 3, SecondParticipationId = 4 };

		Assert.Equal("game", (await Assert.ThrowsAsync<ArgumentNullException>(() => gamesService.SaveAsync(null!))).ParamName);
		game.TournamentId = 0;
		Assert.Equal("game.TournamentId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => gamesService.SaveAsync(game))).ParamName);
		game.TournamentId = 1;
		game.RoundId = 0;
		Assert.Equal("game.RoundId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => gamesService.SaveAsync(game))).ParamName);
		game.RoundId = 2;
		game.FirstParticipationId = 0;
		Assert.Equal("game.FirstParticipationId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => gamesService.SaveAsync(game))).ParamName);
		game.FirstParticipationId = 3;
		game.SecondParticipationId = 0;
		Assert.Equal("game.SecondParticipationId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => gamesService.SaveAsync(game))).ParamName);
		Assert.Equal("gameId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => gamesService.DeleteAsync(1, 2, 0))).ParamName);
		Assert.Equal("result", (await Assert.ThrowsAsync<ArgumentNullException>(() => resultsService.SaveAsync(null!))).ParamName);
		Assert.Equal("result.ParticipationId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => resultsService.SaveAsync(new RoundResultWithoutOpponentModel()))).ParamName);
		Assert.Equal("resultId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => resultsService.DeleteAsync(1, 2, 0))).ParamName);
	}

	[Fact]
	public async Task UpgradePreservesExistingRoundsAndResults()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using var context = new ContextDb(options);
		var migrator = context.GetService<IMigrator>();
		await migrator.MigrateAsync("20261218000000_ParticipationAnonymousName");
		await context.Database.ExecuteSqlRawAsync(
			"INSERT INTO Tournaments (Name, StartDate, IsFide) VALUES ('Open', '2026-01-01', 1)");
		await context.Database.ExecuteSqlRawAsync(
			"INSERT INTO Rounds (TournamentId, Number) SELECT Id, 1 FROM Tournaments");
		await context.Database.ExecuteSqlRawAsync(
			"INSERT INTO Participations (TournamentId, AnonymousName) SELECT Id, 'Player' FROM Tournaments");
		await context.Database.ExecuteSqlRawAsync(
			"INSERT INTO RoundResults (TournamentId, RoundId, ParticipationId, ByeType, ByePoints) SELECT r.TournamentId, r.Id, p.Id, 'Rest', '0' FROM Rounds r JOIN Participations p ON p.TournamentId = r.TournamentId");
		await migrator.MigrateAsync();
		var result = Assert.Single(await context.RoundResults.AsNoTracking().ToListAsync());
		Assert.Equal("Rest", result.ByeType);
		Assert.Equal(0m, result.ByePoints);
		Assert.Null(result.ByeReason);
		Assert.Null(result.ByeWasPlayed);
		Assert.Null(result.ByeAbsent);
	}

	[Fact]
	public async Task GamePersistenceIsAtomicAndRejectsDuplicatePairingsAndRoundResults()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		uint tournamentId;
		uint roundId;
		uint anotherRoundId;
		uint firstId;
		uint secondId;
		uint thirdId;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			var tournament = new TournamentDb { Name = "Open", StartDate = new DateOnly(2026, 1, 1), IsFide = true };
			context.Tournaments.Add(tournament);
			await context.SaveChangesAsync();
			tournamentId = tournament.Id;
			var firstRound = new RoundDb { TournamentId = tournamentId, Number = 1 };
			var secondRound = new RoundDb { TournamentId = tournamentId, Number = 2 };
			var first = new ParticipationDb { TournamentId = tournamentId, AnonymousName = "First" };
			var second = new ParticipationDb { TournamentId = tournamentId, AnonymousName = "Second" };
			var third = new ParticipationDb { TournamentId = tournamentId, AnonymousName = "Third" };
			context.Rounds.AddRange(firstRound, secondRound);
			context.Participations.AddRange(first, second, third);
			await context.SaveChangesAsync();
			roundId = firstRound.Id;
			anotherRoundId = secondRound.Id;
			firstId = first.Id;
			secondId = second.Id;
			thirdId = third.Id;
		}
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		var roundsService = Substitute.For<IRoundsService>();
		roundsService.GetAsync(tournamentId, Arg.Any<uint>()).Returns(call =>
			new RoundModel { Id = call.ArgAt<uint>(1), TournamentId = tournamentId });
		using var services = new ServiceCollection()
			.AddSingleton(factory)
			.AddSingleton<IGamesRepository, GamesRepository>()
			.AddSingleton<IRoundResultsWithoutOpponentRepository, RoundResultsWithoutOpponentRepository>()
			.AddSingleton(roundsService)
			.BuildServiceProvider();
		var gamesService = new GamesService(services);
		var roundResultsWithoutOpponentService = new RoundResultsWithoutOpponentService(services);
		Assert.Equal(1m, roundResultsWithoutOpponentService.GetSuggestedPoints(RoundResultWithoutOpponentTypeEnum.AssignedBye));
		Assert.Equal(0.5m, roundResultsWithoutOpponentService.GetSuggestedPoints(RoundResultWithoutOpponentTypeEnum.RequestedBye));
		Assert.Equal(0m, roundResultsWithoutOpponentService.GetSuggestedPoints(RoundResultWithoutOpponentTypeEnum.Rest));
		Assert.Equal(0m, roundResultsWithoutOpponentService.GetSuggestedPoints(RoundResultWithoutOpponentTypeEnum.NoPoints));
		Assert.Equal(0m, roundResultsWithoutOpponentService.GetSuggestedPoints(RoundResultWithoutOpponentTypeEnum.Forfeit));
		Assert.Throws<ArgumentOutOfRangeException>(() => roundResultsWithoutOpponentService.GetSuggestedPoints((RoundResultWithoutOpponentTypeEnum)999));
		var solo = new RoundResultWithoutOpponentModel
		{
			TournamentId = tournamentId, RoundId = roundId, ParticipationId = thirdId,
			Type = RoundResultWithoutOpponentTypeEnum.RequestedBye, Points = 0.5m, Reason = "Requested", WasPlayed = false
		};
		solo.Id = await roundResultsWithoutOpponentService.SaveAsync(solo);
		var loadedSolo = Assert.Single(await roundResultsWithoutOpponentService.GetAllAsync(tournamentId, roundId));
		Assert.Equal(0.5m, loadedSolo.Points);
		Assert.Equal("Requested", loadedSolo.Reason);
		await Assert.ThrowsAsync<DbException>(() => gamesService.SaveAsync(new GameModel
		{
			TournamentId = tournamentId, RoundId = roundId, FirstParticipationId = firstId, SecondParticipationId = thirdId
		}));
		solo.Reason = "Changed";
		await roundResultsWithoutOpponentService.SaveAsync(solo);
		Assert.Equal("Changed", Assert.Single(await roundResultsWithoutOpponentService.GetAllAsync(tournamentId, roundId)).Reason);
		solo.WasPlayed = true;
		solo.Absent = true;
		await Assert.ThrowsAsync<ArgumentException>(() => roundResultsWithoutOpponentService.SaveAsync(solo));
		var game = new GameModel
		{
			TournamentId = tournamentId, RoundId = roundId,
			FirstParticipationId = firstId, SecondParticipationId = secondId,
			Outcome = Outcome.FirstWin, WasPlayed = true, CountsForFide = false
		};
		game.Id = await gamesService.SaveAsync(game);
		var loaded = Assert.Single(await gamesService.GetAllAsync(tournamentId, roundId));
		Assert.Equal(firstId, loaded.FirstParticipationId);
		Assert.Equal(secondId, loaded.SecondParticipationId);
		Assert.Equal(Outcome.FirstWin, loaded.Outcome);
		Assert.Equal(1m, loaded.FirstPoints);
		Assert.Equal(0m, loaded.SecondPoints);
		Assert.False(loaded.CountsForFide);
		Assert.Null(loaded.CountsForFada);
		await using (var context = new ContextDb(options))
		{
			await context.Database.ExecuteSqlRawAsync(
				"CREATE TRIGGER FailNewResult BEFORE INSERT ON RoundResults BEGIN SELECT RAISE(ABORT, 'test failure'); END");
		}
		game.Outcome = Outcome.Draw;
		await Assert.ThrowsAsync<DbUpdateException>(() => gamesService.SaveAsync(game));
		loaded = Assert.Single(await gamesService.GetAllAsync(tournamentId, roundId));
		Assert.Equal(Outcome.FirstWin, loaded.Outcome);
		await using (var context = new ContextDb(options))
			await context.Database.ExecuteSqlRawAsync("DROP TRIGGER FailNewResult");
		game.Outcome = Outcome.FirstWin;

		await Assert.ThrowsAsync<DbException>(() => gamesService.SaveAsync(new GameModel
		{
			TournamentId = tournamentId, RoundId = roundId, FirstParticipationId = firstId, SecondParticipationId = thirdId
		}));
		await Assert.ThrowsAsync<DbException>(() => roundResultsWithoutOpponentService.SaveAsync(new RoundResultWithoutOpponentModel
		{
			TournamentId = tournamentId, RoundId = roundId, ParticipationId = firstId,
			Type = RoundResultWithoutOpponentTypeEnum.Rest, Points = 0
		}));
		await Assert.ThrowsAsync<DbException>(() => gamesService.SaveAsync(new GameModel
		{
			TournamentId = tournamentId, RoundId = anotherRoundId, FirstParticipationId = secondId, SecondParticipationId = firstId
		}));
		game.SecondParticipationId = firstId;
		await Assert.ThrowsAsync<ArgumentException>(() => gamesService.SaveAsync(game));
		game.SecondParticipationId = secondId;
		game.FirstAbsent = true;
		await Assert.ThrowsAsync<ArgumentException>(() => gamesService.SaveAsync(game));
		game.WasPlayed = false;
		game.Outcome = Outcome.SecondWin;
		game.CountsForFada = true;
		await gamesService.SaveAsync(game);
		loaded = Assert.Single(await gamesService.GetAllAsync(tournamentId, roundId));
		Assert.True(loaded.FirstAbsent);
		Assert.Equal(Outcome.SecondWin, loaded.Outcome);
		Assert.Equal(0m, loaded.FirstPoints);
		Assert.Equal(1m, loaded.SecondPoints);
		Assert.False(loaded.CountsForFide);
		Assert.True(loaded.CountsForFada);
		loaded.Outcome = Outcome.BothLose;
		loaded.SecondAbsent = true;
		await gamesService.SaveAsync(loaded);
		loaded = Assert.Single(await gamesService.GetAllAsync(tournamentId, roundId));
		Assert.False(loaded.CountsForFide);
		Assert.True(loaded.CountsForFada);
		loaded.CountsForFide = null;
		loaded.CountsForFada = null;
		await gamesService.SaveAsync(loaded);
		loaded = Assert.Single(await gamesService.GetAllAsync(tournamentId, roundId));
		Assert.Null(loaded.CountsForFide);
		Assert.Null(loaded.CountsForFada);
		await using (var context = new ContextDb(options))
		{
			Assert.Single(await context.Games.ToListAsync());
			Assert.Equal(3, await context.RoundResults.CountAsync());
		}
		await gamesService.DeleteAsync(tournamentId, roundId, game.Id);
		await roundResultsWithoutOpponentService.DeleteAsync(tournamentId, roundId, solo.Id);
		await using (var context = new ContextDb(options))
		{
			Assert.Empty(await context.Games.ToListAsync());
			Assert.Empty(await context.RoundResults.ToListAsync());
			Assert.Equal(3, await context.Participations.CountAsync());
		}
	}
}
