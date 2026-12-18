namespace Notelo.Logic.Services.Database.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Ratings;
using GameOutcome = Notelo.Logic.Models.MatchOutcomeEnum;

internal class TournamentRatingsRepository : ITournamentRatingsRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public TournamentRatingsRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<List<ParticipationModel>> CalculateAsync(uint tournamentId, Func<TournamentRatingSnapshotModel, Task> calculate)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		await using var transaction = await context.Database.BeginTransactionAsync();
		var tournament = await context.Tournaments.AsNoTracking().SingleOrDefaultAsync(item => item.Id == tournamentId)
			?? throw new KeyNotFoundException($"Tournament {tournamentId} was not found.");
		var participations = await context.Participations.AsNoTracking()
			.Where(item => item.TournamentId == tournamentId)
			.ToListAsync();
		var playerIds = participations.Where(item => item.PlayerId.HasValue)
			.Select(item => item.PlayerId!.Value)
			.Distinct()
			.ToList();
		var names = await context.Players.AsNoTracking()
			.Where(item => playerIds.Contains(item.Id))
			.ToDictionaryAsync(item => item.Id, item => item.Name);
		var participants = participations.Select(item => new ParticipationModel
		{
			Id = item.Id,
			TournamentId = item.TournamentId,
			PlayerId = item.PlayerId,
			PlayerName = item.PlayerId.HasValue && names.TryGetValue(item.PlayerId.Value, out var name)
				? name : item.AnonymousName ?? string.Empty,
			Club = item.Club,
			FideRating = item.FideRating,
			FadaRating = item.FadaRating,
			FideKFactor = item.FideKFactor,
			FadaKFactor = item.FadaKFactor
		}).OrderBy(item => item.PlayerName).ThenBy(item => item.Id).ToList();
		var rounds = await context.Rounds.AsNoTracking()
			.Where(item => item.TournamentId == tournamentId)
			.ToDictionaryAsync(item => item.Id);
		var roundIds = rounds.Keys.ToList();
		var games = await context.Games.AsNoTracking()
			.Where(item => roundIds.Contains(item.RoundId))
			.ToListAsync();
		var results = await context.RoundResults
			.Where(item => item.TournamentId == tournamentId && item.GameId.HasValue)
			.ToListAsync();
		var resultsByGame = results.GroupBy(item => item.GameId!.Value)
			.ToDictionary(group => group.Key, group => group.ToList());
		var snapshot = new TournamentRatingSnapshotModel { Tournament = tournament.ToModel(), Participants = participants };
		foreach (var game in games)
		{
			var gameResults = resultsByGame[game.Id];
			var first = gameResults.Single(item => item.GameSide == GameSideEnum.First);
			var second = gameResults.Single(item => item.GameSide == GameSideEnum.Second);
			snapshot.Games.Add(new TournamentRatingGameModel
			{
				RoundNumber = rounds[game.RoundId].Number,
				Game = new GameModel
				{
					Id = game.Id, TournamentId = tournamentId, RoundId = game.RoundId,
					FirstParticipationId = first.ParticipationId, SecondParticipationId = second.ParticipationId,
					Outcome = (GameOutcome?)game.Outcome, WasPlayed = game.WasPlayed,
					FirstAbsent = game.FirstAbsent, SecondAbsent = game.SecondAbsent,
					CountsForFide = game.CountsForFide, CountsForFada = game.CountsForFada
				}
			});
		}

		await calculate(snapshot);
		foreach (var game in snapshot.Games)
		{
			var gameResults = resultsByGame[game.Game.Id];
			var first = gameResults.Single(item => item.GameSide == GameSideEnum.First);
			var second = gameResults.Single(item => item.GameSide == GameSideEnum.Second);
			first.FideRatingChange = game.FirstFideChange;
			second.FideRatingChange = game.SecondFideChange;
			first.FadaRatingChange = game.FirstFadaChange;
			second.FadaRatingChange = game.SecondFadaChange;
		}
		await context.SaveChangesAsync();
		await transaction.CommitAsync();
		return participants;
	}
}
