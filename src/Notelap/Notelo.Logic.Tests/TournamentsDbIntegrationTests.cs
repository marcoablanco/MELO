namespace Notelo.Logic.Tests;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Ratings;
using Notelo.Logic.Services.Ratings.Fada;
using Notelo.Logic.Services.Ratings.Fide;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using DbCommand = System.Data.Common.DbCommand;
using DbDataReader = System.Data.Common.DbDataReader;
using Xunit;

public class TournamentsDbIntegrationTests
{
	[Fact]
	public async Task AnonymousOpponentCanHaveUnknownRatingsWithoutInventingValues()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Tournaments.Add(new TournamentDb
			{
				Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1),
				IsFide = true, NationalFederationId = FederationDb.FadaId,
				GameDuration = TimeSpan.FromMinutes(90), GameIncrement = TimeSpan.Zero
			});
			context.Rounds.AddRange(
				new RoundDb { Id = 1, TournamentId = 1, Number = 1 },
				new RoundDb { Id = 2, TournamentId = 1, Number = 2 });
			await context.SaveChangesAsync();
		}
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		await using var services = BuildServices(factory);
		var participationsService = services.GetRequiredService<ITournamentParticipationsService>();
		var opponent = await participationsService.GetAsync(1, null, null);
		opponent.PlayerName = "Opponent";

		opponent.Id = await participationsService.SaveAsync(opponent);
		var stored = await participationsService.GetAsync(1, opponent.Id, null);

		Assert.Null(stored.FideRating);
		Assert.Null(stored.FadaRating);
		var player = await participationsService.GetAsync(1, null, null);
		player.PlayerName = "Player";
		player.FideRating = 1500;
		player.FadaRating = 1500;
		player.Id = await participationsService.SaveAsync(player);
		var ratedOpponent = await participationsService.GetAsync(1, null, null);
		ratedOpponent.PlayerName = "Rated opponent";
		ratedOpponent.FideRating = 1500;
		ratedOpponent.FadaRating = 1500;
		ratedOpponent.Id = await participationsService.SaveAsync(ratedOpponent);
		var gamesRepository = services.GetRequiredService<IGamesRepository>();
		await gamesRepository.SaveAsync(new GameModel
		{
			TournamentId = 1, RoundId = 1, FirstParticipationId = player.Id,
			SecondParticipationId = opponent.Id, Outcome = MatchOutcomeEnum.FirstWin, WasPlayed = true
		});
		await gamesRepository.SaveAsync(new GameModel
		{
			TournamentId = 1, RoundId = 2, FirstParticipationId = player.Id,
			SecondParticipationId = ratedOpponent.Id, Outcome = MatchOutcomeEnum.FirstWin, WasPlayed = true
		});
		player = await participationsService.GetAsync(1, player.Id, null);
		Assert.Equal(10m, player.FideRatingChange);
		Assert.Equal(15m, player.FadaRatingChange);
		var unknownGame = Assert.Single(await gamesRepository.GetAllAsync(1, 1));
		Assert.Null(unknownGame.FirstFideRatingChange);
		Assert.Null(unknownGame.FirstFadaRatingChange);
		var ratedGame = Assert.Single(await gamesRepository.GetAllAsync(1, 2));
		Assert.Equal(10m, ratedGame.FirstFideRatingChange);
		Assert.Equal(-10m, ratedGame.SecondFideRatingChange);
		Assert.Equal(15m, ratedGame.FirstFadaRatingChange);
		Assert.Equal(-15m, ratedGame.SecondFadaRatingChange);
		var tournamentsService = services.GetRequiredService<ITournamentsService>();
		var tournament = await tournamentsService.GetAsync(1);
		tournament.IsFide = false;
		await tournamentsService.SaveAsync(tournament);
		tournament.IsFide = true;
		await tournamentsService.SaveAsync(tournament);
		Assert.True((await tournamentsService.GetAsync(1)).IsFide);
	}

	[Fact]
	public async Task TournamentChangesInvalidateAffectedRatingSystems()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		uint tournamentId;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			var tournament = new TournamentDb { Name = "Open", StartDate = new DateOnly(2026, 1, 1), IsFide = true, NationalFederationId = FederationDb.FadaId, NationalKFactor = 20 };
			context.Tournaments.Add(tournament);
			await context.SaveChangesAsync();
			tournamentId = tournament.Id;
			var round = new RoundDb { TournamentId = tournamentId, Number = 1 };
			var participation = new ParticipationDb { TournamentId = tournamentId, AnonymousName = "Player" };
			context.Rounds.Add(round);
			context.Participations.Add(participation);
			await context.SaveChangesAsync();
			context.RoundResults.Add(new RoundResultDb { TournamentId = tournamentId, RoundId = round.Id, ParticipationId = participation.Id, FideRatingChange = 1, FadaRatingChange = 2 });
			await context.SaveChangesAsync();
		}
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = BuildServices(factory);
		var repository = new TournamentsRepository(services);
		var tournamentModel = (await repository.GetAsync(tournamentId))!;

		tournamentModel.Name = "Updated";
		await repository.SaveAsync(tournamentModel);
		await using (var context = new ContextDb(options))
		{
			var result = await context.RoundResults.SingleAsync();
			Assert.Equal(1m, result.FideRatingChange);
			Assert.Equal(2m, result.FadaRatingChange);
		}

		tournamentModel.NationalKFactor = 30;
		await repository.SaveAsync(tournamentModel);
		await using (var context = new ContextDb(options))
		{
			var result = await context.RoundResults.SingleAsync();
			Assert.Equal(1m, result.FideRatingChange);
			Assert.Null(result.FadaRatingChange);
		}

		tournamentModel.StartDate = new DateOnly(2026, 2, 1);
		await repository.SaveAsync(tournamentModel);
		await using (var context = new ContextDb(options))
			Assert.Null((await context.RoundResults.SingleAsync()).FideRatingChange);
	}

	[Fact]
	public async Task TournamentResumesSelectOnlyDisplayedFieldsInTournamentOrder()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var interceptor = new CommandCaptureInterceptor();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection)
															  .AddInterceptors(interceptor)
															  .Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Tournaments.AddRange(
				new TournamentDb { Name = "Older", StartDate = new DateOnly(2025, 1, 1), IsFide = true },
				new TournamentDb { Name = "Zeta", StartDate = new DateOnly(2026, 1, 1), IsFide = true },
				new TournamentDb { Name = "Alpha", StartDate = new DateOnly(2026, 1, 1), IsFide = true });
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = BuildServices(factory);
		var service = new TournamentsService(services);
		interceptor.Commands.Clear();

		var resumes = await service.GetResumesAsync();

		Assert.Equal(new[] { "Alpha", "Zeta", "Older" }, resumes.Select(item => item.Name));
		Assert.Equal(new DateOnly(2026, 1, 1), resumes[0].StartDate);
		Assert.NotEqual(0u, resumes[0].Id);
		var sql = Assert.Single(interceptor.Commands);
		var projection = sql.Split('\n')[0].Trim();
		Assert.Equal("SELECT \"t\".\"Id\", \"t\".\"Name\", \"t\".\"StartDate\"", projection);
	}

	[Fact]
	public async Task DuplicateKeyIsTranslatedWithoutChangingOtherDatabaseErrors()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = BuildServices(factory);
		var service = new TournamentsService(services);
		var tournament = new TournamentModel
		{
			Name = "Open",
			StartDate = new DateOnly(2026, 1, 1),
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero,
			IsFide = true
		};

		await service.SaveAsync(tournament);
		tournament.Name = " OPEN ";
		var duplicate = await Assert.ThrowsAsync<DbException>(() => service.SaveAsync(tournament));
		Assert.Equal(DbErrorEnum.Duplicate, duplicate.Error);
		var updateException = Assert.IsType<DbUpdateException>(duplicate.InnerException);
		var sqliteException = Assert.IsType<SqliteException>(updateException.InnerException);
		Assert.Equal(2067, sqliteException.SqliteExtendedErrorCode);

		tournament.Name = "Árbol";
		var id = await service.SaveAsync(tournament);
		tournament.Name = "árbol";
		duplicate = await Assert.ThrowsAsync<DbException>(() => service.SaveAsync(tournament));
		Assert.Equal(DbErrorEnum.Duplicate, duplicate.Error);
		tournament.Id = id;
		tournament.Name = " open ";
		duplicate = await Assert.ThrowsAsync<DbException>(() => service.SaveAsync(tournament));
		Assert.Equal(DbErrorEnum.Duplicate, duplicate.Error);

		await using (var context = new ContextDb(options))
			await context.Database.ExecuteSqlRawAsync("CREATE TRIGGER TestTournamentFailure BEFORE INSERT ON Tournaments BEGIN SELECT RAISE(ABORT, 'test failure'); END");
		tournament.Id = 0;
		tournament.Name = "Another";
		var otherError = await Assert.ThrowsAsync<DbUpdateException>(() => service.SaveAsync(tournament));
		var otherSqliteError = Assert.IsType<SqliteException>(otherError.InnerException);
		Assert.Equal(1811, otherSqliteError.SqliteExtendedErrorCode);
	}

	[Fact]
	public async Task CreateSearchAndUpdatePreserveTournamentIdentity()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = BuildServices(factory);
		var service = new TournamentsService(services);
		var federations = await service.GetNationalFederationsAsync();
		Assert.Equal(new[] { "FADA", "FEGAXA" }, federations.Select(federation => federation.Name));
		await using (var context = new ContextDb(options))
		{
			context.Federations.Add(new FederationDb { Name = "Another federation" });
			await context.SaveChangesAsync();
		}
		Assert.Equal(3, (await service.GetNationalFederationsAsync()).Count);
		var model = new TournamentModel
		{
			Name = "Open",
			StartDate = new DateOnly(2026, 1, 1),
			EndDate = new DateOnly(2026, 1, 2),
			Location = "Club",
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.FromSeconds(30),
			IsFide = true,
			NationalFederationId = FederationDb.FadaId,
			NationalKFactor = 20
		};
		model.Id = await service.SaveAsync(model);
		Assert.NotEqual(0u, model.Id);
		Assert.Equal(model.Id, Assert.Single(await service.SearchAsync("pen")).Id);
		Assert.Empty(await service.SearchAsync("missing"));

		var loaded = await service.GetAsync(model.Id);
		Assert.Equal(model.StartDate, loaded.StartDate);
		Assert.Equal(model.EndDate, loaded.EndDate);
		Assert.Equal(model.Location, loaded.Location);
		Assert.Equal(model.GameDuration, loaded.GameDuration);
		Assert.Equal(model.GameIncrement, loaded.GameIncrement);
		Assert.True(loaded.IsFide);
		Assert.Equal(FederationDb.FadaId, loaded.NationalFederationId);
		Assert.Equal(20, loaded.NationalKFactor);

		await using (var context = new ContextDb(options))
		{
			context.Rounds.Add(new RoundDb { TournamentId = model.Id, Number = 1 });
			await context.SaveChangesAsync();
		}

		loaded.Name = "Updated";
		loaded.EndDate = null;
		loaded.IsFide = false;
		loaded.NationalKFactor = null;
		Assert.Equal(model.Id, await service.SaveAsync(loaded));
		var updated = await service.GetAsync(model.Id);
		Assert.Equal("Updated", updated.Name);
		Assert.Null(updated.EndDate);
		Assert.False(updated.IsFide);
		Assert.Null(updated.NationalKFactor);
		updated.NationalFederationId = FederationDb.FegaxaId;
		updated.NationalKFactor = 30;
		await service.SaveAsync(updated);
		updated = await service.GetAsync(model.Id);
		Assert.Equal(FederationDb.FegaxaId, updated.NationalFederationId);
		Assert.Equal(30, updated.NationalKFactor);
		Assert.Single(await service.SearchAsync(null));
		await using (var context = new ContextDb(options))
			Assert.Equal(model.Id, (await context.Rounds.SingleAsync()).TournamentId);

		loaded.Id = model.Id + 1;
		var missing = await Assert.ThrowsAsync<DbException>(() => service.SaveAsync(loaded));
		Assert.Equal(DbErrorEnum.NotFound, missing.Error);
		await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetAsync(loaded.Id));

		var fadaTournament = new TournamentModel
		{
			Name = "FADA tournament",
			StartDate = new DateOnly(2026, 2, 1),
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero,
			NationalFederationId = FederationDb.FadaId,
			NationalKFactor = 20
		};
		var fadaId = await service.SaveAsync(fadaTournament);
		Assert.Equal(20, (await service.GetAsync(fadaId)).NationalKFactor);
		Assert.Equal(30, (await service.GetAsync(model.Id)).NationalKFactor);
	}

	[Fact]
	public async Task InvalidTournamentIsNotPersisted()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = BuildServices(factory);
		var service = new TournamentsService(services);
		var tournament = new TournamentModel
		{
			Name = "Open",
			StartDate = new DateOnly(2026, 1, 2),
			EndDate = new DateOnly(2026, 1, 1),
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero,
			IsFide = true
		};
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.EndDate = null;
		tournament.IsFide = false;
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.NationalFederationId = FederationDb.FadaId;
		tournament.GameIncrement = null;
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.GameIncrement = TimeSpan.FromSeconds(-1);
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.GameIncrement = TimeSpan.Zero;
		tournament.GameDuration = null;
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.GameDuration = TimeSpan.FromSeconds(-1);
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.GameDuration = TimeSpan.FromMinutes(90);
		tournament.NationalKFactor = -1;
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.NationalKFactor = null;
		tournament.NationalFederationId = null;
		tournament.IsFide = true;
		tournament.NationalKFactor = 15;
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.NationalKFactor = null;
		tournament.Name = " ";
		await Assert.ThrowsAnyAsync<ArgumentException>(() => service.SaveAsync(tournament));
		Assert.Empty(await service.SearchAsync(null));
	}

	[Fact]
	public async Task DeleteTournamentRemovesTournamentDataButKeepsPlayers()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Players.Add(new PlayerDb { Id = 1, Name = "Ana" });
			context.Tournaments.Add(new TournamentDb { Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1) });
			context.Participations.Add(new ParticipationDb { Id = 1, TournamentId = 1, PlayerId = 1 });
			context.Rounds.Add(new RoundDb { Id = 1, TournamentId = 1, Number = 1 });
			context.Games.Add(new GameDb { Id = 1, RoundId = 1 });
			context.RoundResults.Add(new RoundResultDb
			{
				Id = 1,
				TournamentId = 1,
				RoundId = 1,
				ParticipationId = 1,
				GameId = 1,
				GameSide = GameSideEnum.First
			});
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = BuildServices(factory);
		var service = new TournamentsService(services);

		await service.DeleteAsync(1);

		await using (var context = new ContextDb(options))
		{
			Assert.Empty(await context.Tournaments.ToListAsync());
			Assert.Empty(await context.Participations.ToListAsync());
			Assert.Empty(await context.Rounds.ToListAsync());
			Assert.Empty(await context.Games.ToListAsync());
			Assert.Empty(await context.RoundResults.ToListAsync());
			Assert.Equal("Ana", (await context.Players.SingleAsync()).Name);
		}

		var missing = await Assert.ThrowsAsync<DbException>(() => service.DeleteAsync(1));
		Assert.Equal(DbErrorEnum.NotFound, missing.Error);
	}

	[Fact]
	public async Task AddingFideAllowsParticipantsWithUnknownRatingsAndIdentifiers()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		await using var services = BuildServices(factory);
		var tournamentsService = services.GetRequiredService<ITournamentsService>();
		var playersService = services.GetRequiredService<IPlayersService>();
		var participationsService = services.GetRequiredService<ITournamentParticipationsService>();
		var tournament = new TournamentModel
		{
			Name = "National Open",
			StartDate = new DateOnly(2026, 1, 1),
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero,
			NationalFederationId = FederationDb.FadaId
		};
		tournament.Id = await tournamentsService.SaveAsync(tournament);
		var playerId = await playersService.SaveAsync(new PlayerModel { Name = "Ana" });
		var participation = await participationsService.GetAsync(tournament.Id, null, playerId);
		var participationId = await participationsService.SaveAsync(participation);

		tournament.IsFide = true;
		await tournamentsService.SaveAsync(tournament);

		Assert.True((await tournamentsService.GetAsync(tournament.Id)).IsFide);
		participation = await participationsService.GetAsync(tournament.Id, participationId, null);
		Assert.Null(participation.FideRating);
		Assert.Null(participation.FadaRating);
	}

	[Fact]
	public async Task RemovingRatingSystemsClearsOnlyTheirChangesAndKeepsRatings()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		await using var services = BuildServices(factory);
		var tournamentsService = services.GetRequiredService<ITournamentsService>();
		var playersService = services.GetRequiredService<IPlayersService>();
		var participationsService = services.GetRequiredService<ITournamentParticipationsService>();
		var tournament = new TournamentModel
		{
			Name = "Rated Open",
			StartDate = new DateOnly(2026, 1, 1),
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero,
			IsFide = true,
			NationalFederationId = FederationDb.FadaId
		};
		tournament.Id = await tournamentsService.SaveAsync(tournament);
		var playerId = await playersService.SaveAsync(new PlayerModel
		{
			Name = "Ana",
			Identifiers = new List<PlayerIdentifierModel>
			{
				new() { FederationId = FederationDb.FideId, Identifier = "100" },
				new() { FederationId = FederationDb.FadaId, Identifier = "200" }
			}
		});
		var participation = await participationsService.GetAsync(tournament.Id, null, playerId);
		participation.FideRating = 1200;
		participation.FadaRating = 1100;
		var participationId = await participationsService.SaveAsync(participation);
		uint roundId;
		await using (var context = new ContextDb(options))
		{
			context.Rounds.Add(new RoundDb { TournamentId = tournament.Id, Number = 1 });
			await context.SaveChangesAsync();
			roundId = await context.Rounds.Select(round => round.Id).SingleAsync();
			context.RoundResults.Add(new RoundResultDb
			{
				TournamentId = tournament.Id,
				RoundId = roundId,
				ParticipationId = participationId,
				FideRatingChange = 4,
				FadaRatingChange = -3
			});
			await context.SaveChangesAsync();
		}

		tournament.IsFide = false;
		await tournamentsService.SaveAsync(tournament);
		var updatedParticipation = await participationsService.GetAsync(tournament.Id, participationId, null);
		Assert.Equal(1200, updatedParticipation.FideRating);
		Assert.Equal(1100, updatedParticipation.FadaRating);
		Assert.Null(updatedParticipation.FideRatingChange);
		Assert.Null(updatedParticipation.FadaRatingChange);
		Assert.Equal(-3, await GetFadaRatingAsync(options, tournament.Id));

		tournament.IsFide = true;
		await tournamentsService.SaveAsync(tournament);
		tournament.NationalFederationId = null;
		await tournamentsService.SaveAsync(tournament);
		updatedParticipation = await participationsService.GetAsync(tournament.Id, participationId, null);
		Assert.Null(updatedParticipation.FadaRatingChange);
		Assert.Null(await GetFadaRatingAsync(options, tournament.Id));
	}

	[Fact]
	public async Task ParticipationViewsRecalculateEstimatesAfterGameAndRatingChanges()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Tournaments.Add(new TournamentDb
			{
				Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1), IsFide = true,
				NationalFederationId = FederationDb.FadaId, NationalKFactor = 30,
				GameDuration = TimeSpan.FromMinutes(90), GameIncrement = TimeSpan.Zero
			});
			context.Rounds.Add(new RoundDb { Id = 1, TournamentId = 1, Number = 1 });
			context.Participations.AddRange(
				new ParticipationDb { Id = 1, TournamentId = 1, AnonymousName = "Ana", FideRating = 1500, FadaRating = 1400 },
				new ParticipationDb { Id = 2, TournamentId = 1, AnonymousName = "Luis", FideRating = 1500, FadaRating = 1400 });
			await context.SaveChangesAsync();
		}
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		await using var services = BuildServices(factory);
		var repository = services.GetRequiredService<IGamesRepository>();
		var participationsService = services.GetRequiredService<ITournamentParticipationsService>();
		var game = new GameModel
		{
			TournamentId = 1, RoundId = 1, FirstParticipationId = 1, SecondParticipationId = 2,
			Outcome = MatchOutcomeEnum.FirstWin, WasPlayed = true
		};
		game.Id = await repository.SaveAsync(game);
		var participants = await participationsService.GetAllAsync(1);
		Assert.Equal(10m, participants.Single(item => item.Id == 1).FideRatingChange);
		Assert.Equal(-15m, participants.Single(item => item.Id == 2).FadaRatingChange);
		await using (var context = new ContextDb(options))
		{
			var results = await context.RoundResults.OrderBy(item => item.ParticipationId).ToListAsync();
			Assert.Equal(10m, results[0].FideRatingChange);
			Assert.Equal(15m, results[0].FadaRatingChange);
			Assert.Equal(-10m, results[1].FideRatingChange);
			Assert.Equal(-15m, results[1].FadaRatingChange);
		}

		var player = await participationsService.GetAsync(1, 2, null);
		player.FideRating = 1600;
		await participationsService.SaveAsync(player);
		await using (var context = new ContextDb(options))
		{
			var results = await context.RoundResults.ToListAsync();
			Assert.All(results, result => Assert.Null(result.FideRatingChange));
			Assert.All(results, result => Assert.Null(result.FadaRatingChange));
		}
		var first = await participationsService.GetAsync(1, 1, null);
		Assert.Equal(12.8m, first.FideRatingChange);
		Assert.True(first.FadaRatingChange > 15m);
		await using (var context = new ContextDb(options))
		{
			var results = await context.RoundResults.OrderBy(item => item.ParticipationId).ToListAsync();
			Assert.Equal(12.8m, results[0].FideRatingChange);
			Assert.Equal(-12.8m, results[1].FideRatingChange);
			Assert.True(results[0].FadaRatingChange > 15m);
			Assert.True(results[1].FadaRatingChange < -15m);
		}

		game.CountsForFide = false;
		game.CountsForFada = false;
		await repository.SaveAsync(game);
		first = await participationsService.GetAsync(1, 1, null);
		Assert.Null(first.FideRatingChange);
		Assert.Null(first.FadaRatingChange);
		await using (var context = new ContextDb(options))
		{
			var results = await context.RoundResults.ToListAsync();
			Assert.All(results, result => Assert.Null(result.FideRatingChange));
			Assert.All(results, result => Assert.Null(result.FadaRatingChange));
		}
	}

	[Fact]
	public async Task NewParticipationCopiesPreviousRatingsButNotPreviousTournamentK()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Tournaments.AddRange(
				new TournamentDb { Id = 1, Name = "Earlier", StartDate = new DateOnly(2025, 1, 1), NationalFederationId = FederationDb.FadaId, NationalKFactor = 10 },
				new TournamentDb { Id = 2, Name = "Later", StartDate = new DateOnly(2026, 1, 1), NationalFederationId = FederationDb.FadaId, NationalKFactor = 30 });
			context.Players.Add(new PlayerDb { Id = 1, Name = "Ana" });
			context.Participations.Add(new ParticipationDb
			{
				Id = 1, TournamentId = 1, PlayerId = 1, FideRating = 1500,
				FadaRating = 1400, FadaKFactor = 5
			});
			await context.SaveChangesAsync();
		}
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		await using var services = BuildServices(factory);
		var participation = await services.GetRequiredService<ITournamentParticipationsRepository>().CreateAsync(2, 1);

		Assert.Equal(1500, participation.FideRating);
		Assert.Equal(1400, participation.FadaRating);
		Assert.Null(participation.FadaKFactor);
	}

	[Fact]
	public async Task FadaTournamentKIsInheritedUnlessParticipationHasAnOverride()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Tournaments.Add(new TournamentDb
			{
				Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1),
				NationalFederationId = FederationDb.FadaId, NationalKFactor = 30,
				GameDuration = TimeSpan.FromMinutes(90), GameIncrement = TimeSpan.Zero
			});
			context.Rounds.Add(new RoundDb { Id = 1, TournamentId = 1, Number = 1 });
			await context.SaveChangesAsync();
		}
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		await using var services = BuildServices(factory);
		var participationsService = services.GetRequiredService<ITournamentParticipationsService>();
		var first = await participationsService.GetAsync(1, null, null);
		first.PlayerName = "Ana";
		first.FadaRating = 1500;
		first.Id = await participationsService.SaveAsync(first);
		var second = await participationsService.GetAsync(1, null, null);
		second.PlayerName = "Luis";
		second.FadaRating = 1500;
		second.FadaKFactor = 10;
		second.Id = await participationsService.SaveAsync(second);
		Assert.Null(first.FadaKFactor);
		await services.GetRequiredService<IGamesRepository>().SaveAsync(new GameModel
		{
			TournamentId = 1, RoundId = 1, FirstParticipationId = first.Id, SecondParticipationId = second.Id,
			Outcome = MatchOutcomeEnum.FirstWin, WasPlayed = true
		});
		var participants = await participationsService.GetAllAsync(1);
		Assert.Null(participants.Single(item => item.Id == first.Id).FadaKFactor);
		Assert.Equal(15m, participants.Single(item => item.Id == first.Id).FadaRatingChange);
		Assert.Equal(-5m, participants.Single(item => item.Id == second.Id).FadaRatingChange);

		var tournamentsService = services.GetRequiredService<ITournamentsService>();
		var tournament = await tournamentsService.GetAsync(1);
		tournament.NationalKFactor = 20;
		await tournamentsService.SaveAsync(tournament);
		participants = await participationsService.GetAllAsync(1);
		Assert.Equal(10m, participants.Single(item => item.Id == first.Id).FadaRatingChange);
		Assert.Equal(-5m, participants.Single(item => item.Id == second.Id).FadaRatingChange);

		second = participants.Single(item => item.Id == second.Id);
		second.FadaKFactor = null;
		await participationsService.SaveAsync(second);
		participants = await participationsService.GetAllAsync(1);
		Assert.Equal(-10m, participants.Single(item => item.Id == second.Id).FadaRatingChange);
	}

	[Fact]
	public async Task FailureSavingOnePlayerRollsBackBothRatingChanges()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Tournaments.Add(new TournamentDb { Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1), IsFide = true, GameDuration = TimeSpan.FromMinutes(90), GameIncrement = TimeSpan.Zero });
			context.Rounds.Add(new RoundDb { Id = 1, TournamentId = 1, Number = 1 });
			context.Participations.AddRange(
				new ParticipationDb { Id = 1, TournamentId = 1, AnonymousName = "Ana", FideRating = 1500 },
				new ParticipationDb { Id = 2, TournamentId = 1, AnonymousName = "Luis", FideRating = 1500 });
			await context.SaveChangesAsync();
		}
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		await using var services = BuildServices(factory);
		await services.GetRequiredService<IGamesRepository>().SaveAsync(new GameModel
		{
			TournamentId = 1, RoundId = 1, FirstParticipationId = 1, SecondParticipationId = 2,
			Outcome = MatchOutcomeEnum.FirstWin, WasPlayed = true
		});
		await using (var context = new ContextDb(options))
			await context.Database.ExecuteSqlRawAsync("CREATE TRIGGER FailSecondRating BEFORE UPDATE ON RoundResults WHEN NEW.ParticipationId = 2 BEGIN SELECT RAISE(ABORT, 'test failure'); END");

		await Assert.ThrowsAsync<DbUpdateException>(() => services.GetRequiredService<ITournamentParticipationsService>().GetAllAsync(1));

		await using (var context = new ContextDb(options))
		{
			var results = await context.RoundResults.ToListAsync();
			Assert.Equal(2, results.Count);
			Assert.All(results, result => Assert.Null(result.FideRatingChange));
		}
	}

	[Fact]
	public async Task RatingSnapshotPreventsConcurrentWritesUntilCalculationCompletes()
	{
		var connectionString = new SqliteConnectionStringBuilder
		{
			DataSource = Guid.NewGuid().ToString(),
			Mode = SqliteOpenMode.Memory,
			Cache = SqliteCacheMode.Shared,
			DefaultTimeout = 1
		}.ToString();
		await using var anchor = new SqliteConnection(connectionString);
		await anchor.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connectionString).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Tournaments.Add(new TournamentDb { Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1) });
			await context.SaveChangesAsync();
		}
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		await using var services = BuildServices(factory);
		var repository = services.GetRequiredService<ITournamentRatingsRepository>();
		var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var calculation = repository.CalculateAsync(1, async snapshot =>
		{
			Assert.Equal("Open", snapshot.Tournament.Name);
			entered.SetResult();
			await release.Task;
		});
		await entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
		try
		{
			await using var writer = new SqliteConnection(connectionString);
			await writer.OpenAsync();
			await using var command = writer.CreateCommand();
			command.CommandText = "UPDATE Tournaments SET IsFide = 1 WHERE Id = 1";
			var exception = await Assert.ThrowsAsync<SqliteException>(() => Task.Run(() => command.ExecuteNonQuery()));
			Assert.Contains(exception.SqliteErrorCode, new[] { 5, 6 });
		}
		finally
		{
			release.SetResult();
			await calculation;
		}
		await using (var context = new ContextDb(options))
		{
			var tournament = await context.Tournaments.SingleAsync();
			Assert.False(tournament.IsFide);
			tournament.IsFide = true;
			await context.SaveChangesAsync();
		}
	}

	private ServiceProvider BuildServices(IDbContextFactory<ContextDb> factory)
	{
		return new ServiceCollection()
			.AddSingleton(factory)
			.AddSingleton<ITournamentsRepository>(serviceProvider => new TournamentsRepository(serviceProvider))
			.AddSingleton<ITournamentParticipationsRepository>(serviceProvider =>
				new TournamentParticipationsRepository(serviceProvider))
			.AddSingleton<ITournamentRatingsRepository, TournamentRatingsRepository>()
			.AddSingleton<IPlayersRepository>(serviceProvider => new PlayersRepository(serviceProvider))
			.AddSingleton<IPlayersService>(serviceProvider => new PlayersService(serviceProvider))
			.AddSingleton<ITournamentsService>(serviceProvider => new TournamentsService(serviceProvider))
			.AddSingleton<IRoundsRepository, RoundsRepository>()
			.AddSingleton<IGamesRepository, GamesRepository>()
			.AddSingleton<IFideRatingsService, FideRatingsService>()
			.AddSingleton<IFadaRatingsService, FadaRatingsService>()
			.AddSingleton<TournamentRatingsService>()
			.AddSingleton<ITournamentParticipationsService>(serviceProvider =>
				new TournamentParticipationsService(serviceProvider))
			.BuildServiceProvider();
	}

	private async Task<decimal?> GetFadaRatingAsync(DbContextOptions<ContextDb> options, uint tournamentId)
	{
		await using var context = new ContextDb(options);
		return await context.RoundResults
			.Where(result => result.TournamentId == tournamentId)
			.Select(result => result.FadaRatingChange)
			.SingleAsync();
	}

	private sealed class CommandCaptureInterceptor : DbCommandInterceptor
	{
		public List<string> Commands { get; } = new();

		public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
			DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
			CancellationToken cancellationToken = default)
		{
			Commands.Add(command.CommandText);
			return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
		}
	}
}
