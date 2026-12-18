namespace Notelo.Logic.Services.Ratings;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Ratings.Fada;
using Notelo.Logic.Services.Ratings.Fide;

internal class TournamentRatingsService
{
	private readonly IRoundsRepository roundsRepository;
	private readonly IGamesRepository gamesRepository;
	private readonly IFideRatingsService fideRatingsService;
	private readonly IFadaRatingsService fadaRatingsService;

	public TournamentRatingsService(IServiceProvider serviceProvider)
	{
		roundsRepository = serviceProvider.GetRequiredService<IRoundsRepository>();
		gamesRepository = serviceProvider.GetRequiredService<IGamesRepository>();
		fideRatingsService = serviceProvider.GetRequiredService<IFideRatingsService>();
		fadaRatingsService = serviceProvider.GetRequiredService<IFadaRatingsService>();
	}

	public async Task CalculateAsync(TournamentModel tournament, List<ParticipationModel> participants)
	{
		var byId = participants.ToDictionary(participant => participant.Id);
		foreach (var participant in participants)
		{
			participant.FideRatingChange = null;
			participant.FadaRatingChange = null;
		}

		var rounds = await roundsRepository.GetAllAsync(tournament.Id);
		foreach (var round in rounds)
		{
			var games = await gamesRepository.GetAllAsync(tournament.Id, round.Id);
			foreach (var game in games)
			{
				var first = byId[game.FirstParticipationId];
				var second = byId[game.SecondParticipationId];
				if (!game.FirstPoints.HasValue || !game.SecondPoints.HasValue)
					continue;

				var firstGame = CreateGame(tournament, round, first, second, game.FirstPoints.Value);
				var secondGame = CreateGame(tournament, round, second, first, game.SecondPoints.Value);
				if (tournament.IsFide && tournament.StartDate >= new DateOnly(2024, 3, 1) &&
					CountsForFide(tournament, game, first, second))
				{
					first.FideRatingChange = Add(first.FideRatingChange, await fideRatingsService.GetVariationAsync(firstGame));
					second.FideRatingChange = Add(second.FideRatingChange, await fideRatingsService.GetVariationAsync(secondGame));
				}

				if (tournament.NationalFederationId == FederationModel.FadaId &&
					CountsForFada(tournament, game))
				{
					first.FadaRatingChange = Add(first.FadaRatingChange, await fadaRatingsService.GetVariationAsync(firstGame));
					second.FadaRatingChange = Add(second.FadaRatingChange, await fadaRatingsService.GetVariationAsync(secondGame));
				}
			}
		}
	}

	private TournamentGameModel CreateGame(TournamentModel tournament, RoundModel round,
		ParticipationModel player, ParticipationModel opponent, decimal points)
	{
		var playerTournament = new PlayerTournamentModel(tournament.Name, player.PlayerName,
			player.FideRating, player.FadaRating, tournament.StartDate)
		{
			FideKFactor = player.FideKFactor ?? 20,
			NationalKFactor = player.FadaKFactor ?? tournament.NationalKFactor
		};
		GameResultModel result;
		if (points == 1m)
			result = GameResultModel.Win;
		else if (points == 0.5m)
			result = GameResultModel.Draw;
		else
			result = GameResultModel.Loss;
		return new TournamentGameModel(playerTournament, round.Number, opponent.PlayerName, result,
			opponent.FideRating, opponent.FadaRating);
	}

	private bool CountsForFide(TournamentModel tournament, GameModel game,
		ParticipationModel first, ParticipationModel second)
	{
		if (game.CountsForFide.HasValue)
			return game.CountsForFide.Value;
		if (game.WasPlayed != true || game.FirstAbsent == true || game.SecondAbsent == true ||
			!first.FideRating.HasValue || !second.FideRating.HasValue ||
			first.FideRating <= 0 || second.FideRating <= 0)
			return false;
		var minutes = GetTotalMinutes(tournament);
		if (!minutes.HasValue)
			return false;
		if (first.FideRating >= 2400 || second.FideRating >= 2400)
			return minutes >= 120;
		if (first.FideRating >= 1800 || second.FideRating >= 1800)
			return minutes >= 90;
		return minutes >= 60;
	}

	private bool CountsForFada(TournamentModel tournament, GameModel game)
	{
		if (game.CountsForFada.HasValue)
			return game.CountsForFada.Value;
		return game.WasPlayed == true && game.FirstAbsent != true && game.SecondAbsent != true &&
			GetTotalMinutes(tournament) >= 3;
	}

	private decimal? GetTotalMinutes(TournamentModel tournament)
	{
		if (!tournament.GameDuration.HasValue || !tournament.GameIncrement.HasValue)
			return null;
		return (decimal)tournament.GameDuration.Value.Ticks / TimeSpan.TicksPerMinute +
			(decimal)tournament.GameIncrement.Value.Ticks * 60 / TimeSpan.TicksPerMinute;
	}

	private decimal? Add(decimal? total, decimal? variation)
	{
		if (!variation.HasValue)
			return total;
		return (total ?? 0m) + variation.Value;
	}
}
