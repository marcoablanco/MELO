namespace Notelo.Logic.Services.Database.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;
using GameOutcome = Notelo.Logic.Models.MatchOutcomeEnum;
using GameOutcomeDb = Notelo.Logic.Services.Database.Models.GameOutcomeEnum;

internal class GamesRepository : IGamesRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public GamesRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<List<GameModel>> GetAllAsync(uint tournamentId, uint roundId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var games = await context.Games.AsNoTracking()
			.Where(game => game.RoundId == roundId)
			.OrderBy(game => game.Id)
			.ToListAsync();
		var results = await context.RoundResults.AsNoTracking()
			.Where(result => result.TournamentId == tournamentId && result.RoundId == roundId && result.GameId != null)
			.ToListAsync();
		var models = new List<GameModel>();
		foreach (var game in games)
		{
			var first = results.Single(result => result.GameId == game.Id && result.GameSide == GameSideEnum.First);
			var second = results.Single(result => result.GameId == game.Id && result.GameSide == GameSideEnum.Second);
			models.Add(new GameModel
			{
				Id = game.Id,
				TournamentId = tournamentId,
				RoundId = roundId,
				FirstParticipationId = first.ParticipationId,
				SecondParticipationId = second.ParticipationId,
				Outcome = (GameOutcome?)game.Outcome,
				WasPlayed = game.WasPlayed,
				FirstAbsent = game.FirstAbsent,
				SecondAbsent = game.SecondAbsent,
				CountsForFide = game.CountsForFide,
				CountsForFada = game.CountsForFada,
				FirstFideRatingChange = first.FideRatingChange,
				SecondFideRatingChange = second.FideRatingChange,
				FirstFadaRatingChange = first.FadaRatingChange,
				SecondFadaRatingChange = second.FadaRatingChange
			});
		}
		return models;
	}

	public async Task<uint> SaveAsync(GameModel game)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		await using var transaction = await context.Database.BeginTransactionAsync();
		var gameId = await SaveGameAsync(context, game, game.FirstParticipationId, game.SecondParticipationId);
		await transaction.CommitAsync();
		return gameId;
	}

	public async Task<uint> SaveWithAnonymousOpponentAsync(GameModel game, uint personalParticipationId, int? fideRating, int? fadaRating)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		await using var transaction = await context.Database.BeginTransactionAsync();
		var personalIsFirst = game.FirstParticipationId == personalParticipationId;
		var opponentId = personalIsFirst ? game.SecondParticipationId : game.FirstParticipationId;
		ParticipationDb opponent;
		if (opponentId == 0)
		{
			if (game.Id != 0)
			{
				var existingGame = await context.Games.AnyAsync(item => item.Id == game.Id && item.RoundId == game.RoundId);
				var results = await context.RoundResults.AsNoTracking().Where(item => item.GameId == game.Id).ToListAsync();
				if (!existingGame || results.Count != 2 || results.Count(item =>
					item.TournamentId == game.TournamentId && item.RoundId == game.RoundId) != 2 ||
					results.Count(item => item.ParticipationId == personalParticipationId) != 1)
					throw new DbException(DbErrorEnum.NotFound, "The game does not match the personal participation.");
			}
			opponent = new ParticipationDb { TournamentId = game.TournamentId };
			context.Participations.Add(opponent);
		}
		else
		{
			opponent = await context.Participations.SingleOrDefaultAsync(item =>
				item.Id == opponentId && item.TournamentId == game.TournamentId)
				?? throw new DbException(DbErrorEnum.NotFound, "The opponent participation was not found.");
			if (opponent.PlayerId.HasValue || !string.IsNullOrWhiteSpace(opponent.AnonymousName))
				throw new DbException(DbErrorEnum.InUse, "The opponent is not unnamed.");
			var existingGame = await context.Games.AnyAsync(item => item.Id == game.Id && item.RoundId == game.RoundId);
			var results = await context.RoundResults.AsNoTracking().Where(item => item.GameId == game.Id).ToListAsync();
			if (!existingGame || results.Count != 2 ||
				results.Count(item => item.TournamentId == game.TournamentId && item.RoundId == game.RoundId &&
					(item.ParticipationId == personalParticipationId || item.ParticipationId == opponentId)) != 2 ||
				!results.Any(item => item.ParticipationId == personalParticipationId) ||
				!results.Any(item => item.ParticipationId == opponentId))
				throw new DbException(DbErrorEnum.NotFound, "The game does not match these participations.");
			if (await context.RoundResults.AnyAsync(item => item.ParticipationId == opponentId && item.GameId != game.Id))
				throw new DbException(DbErrorEnum.InUse, "The opponent has other results.");
		}

		opponent.FideRating = fideRating;
		opponent.FadaRating = fadaRating;
		await context.SaveChangesAsync();
		var firstId = personalIsFirst ? personalParticipationId : opponent.Id;
		var secondId = personalIsFirst ? opponent.Id : personalParticipationId;
		var gameId = await SaveGameAsync(context, game, firstId, secondId);
		await transaction.CommitAsync();
		game.Id = gameId;
		game.FirstParticipationId = firstId;
		game.SecondParticipationId = secondId;
		return gameId;
	}

	public async Task DeleteAsync(uint tournamentId, uint roundId, uint gameId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var roundExists = await context.Rounds.AnyAsync(round => round.Id == roundId && round.TournamentId == tournamentId);
		if (!roundExists)
			throw new DbException(DbErrorEnum.NotFound, "The round was not found.");
		var game = await context.Games.SingleOrDefaultAsync(item => item.Id == gameId && item.RoundId == roundId)
			?? throw new DbException(DbErrorEnum.NotFound, "The game was not found.");
		context.Games.Remove(game);
		await context.SaveChangesAsync();
	}

	private async Task<uint> SaveGameAsync(ContextDb context, GameModel game, uint firstId, uint secondId)
	{
		if (!await context.Rounds.AnyAsync(round => round.Id == game.RoundId && round.TournamentId == game.TournamentId))
			throw new DbException(DbErrorEnum.NotFound, "The round was not found.");
		var participants = await context.Participations.CountAsync(participation =>
			participation.TournamentId == game.TournamentId &&
			(participation.Id == firstId || participation.Id == secondId));
		if (participants != 2)
			throw new DbException(DbErrorEnum.NotFound, "Both participants must belong to the tournament.");
		var occupied = await context.RoundResults.AnyAsync(result =>
			result.RoundId == game.RoundId && result.GameId != game.Id &&
			(result.ParticipationId == firstId || result.ParticipationId == secondId));
		if (occupied)
			throw new DbException(DbErrorEnum.Duplicate, "A participant already has a result in this round.");

		var priorGames = await context.RoundResults.AsNoTracking()
			.Where(result => result.TournamentId == game.TournamentId && result.GameId != null && result.GameId != game.Id &&
				(result.ParticipationId == firstId || result.ParticipationId == secondId))
			.ToListAsync();
		if (priorGames.GroupBy(result => result.GameId).Any(group =>
			group.Any(result => result.ParticipationId == firstId) &&
			group.Any(result => result.ParticipationId == secondId)))
			throw new DbException(DbErrorEnum.Duplicate, "These participants have already played each other.");

		GameDb entity;
		if (game.Id == 0)
		{
			entity = new GameDb { RoundId = game.RoundId };
			context.Games.Add(entity);
			await context.SaveChangesAsync();
		}
		else
		{
			entity = await context.Games.SingleOrDefaultAsync(item => item.Id == game.Id && item.RoundId == game.RoundId)
				?? throw new DbException(DbErrorEnum.NotFound, "The game was not found.");
			var previousResults = await context.RoundResults.Where(result => result.GameId == entity.Id).ToListAsync();
			context.RoundResults.RemoveRange(previousResults);
			await context.SaveChangesAsync();
		}

		entity.Outcome = (GameOutcomeDb?)game.Outcome;
		entity.WasPlayed = game.WasPlayed;
		entity.FirstAbsent = game.FirstAbsent;
		entity.SecondAbsent = game.SecondAbsent;
		entity.CountsForFide = game.CountsForFide;
		entity.CountsForFada = game.CountsForFada;
		context.RoundResults.Add(new RoundResultDb
		{
			TournamentId = game.TournamentId, RoundId = game.RoundId, GameId = entity.Id,
			ParticipationId = firstId, GameSide = GameSideEnum.First
		});
		context.RoundResults.Add(new RoundResultDb
		{
			TournamentId = game.TournamentId, RoundId = game.RoundId, GameId = entity.Id,
			ParticipationId = secondId, GameSide = GameSideEnum.Second
		});
		await context.SaveChangesAsync();
		return entity.Id;
	}
}
