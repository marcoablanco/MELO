namespace Notelo.Logic.Services.Ratings;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Ratings.Fada;
using Notelo.Logic.Services.Ratings.Fide;

internal class TournamentRatingsService
{
	private readonly IFideRatingsService fideRatingsService;
	private readonly IFadaRatingsService fadaRatingsService;

	public TournamentRatingsService(IServiceProvider serviceProvider)
	{
		fideRatingsService = serviceProvider.GetRequiredService<IFideRatingsService>();
		fadaRatingsService = serviceProvider.GetRequiredService<IFadaRatingsService>();
	}

	public async Task CalculateAsync(TournamentRatingSnapshotModel snapshot)
	{
		var tournament = snapshot.Tournament;
		var participants = snapshot.Participants;
		var byId = participants.ToDictionary(participant => participant.Id);
		foreach (var participant in participants)
		{
			participant.FideRatingChange = null;
			participant.FadaRatingChange = null;
		}

		foreach (var ratedGame in snapshot.Games)
		{
			var game = ratedGame.Game;
			ratedGame.FirstFideChange = null;
			ratedGame.SecondFideChange = null;
			ratedGame.FirstFadaChange = null;
			ratedGame.SecondFadaChange = null;
			var first = byId[game.FirstParticipationId];
			var second = byId[game.SecondParticipationId];
			if (!game.FirstPoints.HasValue || !game.SecondPoints.HasValue)
				continue;

			var firstGame = CreateGame(tournament, ratedGame.RoundNumber, first, second, game.FirstPoints.Value);
			var secondGame = CreateGame(tournament, ratedGame.RoundNumber, second, first, game.SecondPoints.Value);
			if (tournament.IsFide && tournament.StartDate >= new DateOnly(2024, 3, 1) &&
				CountsForFide(tournament, game, first, second))
			{
				ratedGame.FirstFideChange = await fideRatingsService.GetVariationAsync(firstGame);
				ratedGame.SecondFideChange = await fideRatingsService.GetVariationAsync(secondGame);
				first.FideRatingChange = Add(first.FideRatingChange, ratedGame.FirstFideChange);
				second.FideRatingChange = Add(second.FideRatingChange, ratedGame.SecondFideChange);
			}

			if (tournament.NationalFederationId == FederationModel.FadaId &&
				CountsForFada(tournament, game))
			{
				ratedGame.FirstFadaChange = await fadaRatingsService.GetVariationAsync(firstGame);
				ratedGame.SecondFadaChange = await fadaRatingsService.GetVariationAsync(secondGame);
				first.FadaRatingChange = Add(first.FadaRatingChange, ratedGame.FirstFadaChange);
				second.FadaRatingChange = Add(second.FadaRatingChange, ratedGame.SecondFadaChange);
			}
		}
	}

	private TournamentGameModel CreateGame(TournamentModel tournament, int roundNumber,
		ParticipationModel player, ParticipationModel opponent, decimal points)
	{
		var nationalKFactor = player.FadaKFactor ?? tournament.NationalKFactor;
		if (!nationalKFactor.HasValue && tournament.NationalFederationId == FederationModel.FadaId &&
			tournament.GameDuration.HasValue && tournament.GameIncrement.HasValue)
			nationalKFactor = fadaRatingsService.GetNationalKFactor(tournament.GameDuration.Value, tournament.GameIncrement.Value);
		var playerTournament = new PlayerTournamentModel(tournament.Name, player.PlayerName,
			player.FideRating, player.FadaRating, tournament.StartDate)
		{
			FideKFactor = player.FideKFactor ?? 20,
			NationalKFactor = nationalKFactor
		};
		GameResultModel result;
		if (points == 1m)
			result = GameResultModel.Win;
		else if (points == 0.5m)
			result = GameResultModel.Draw;
		else
			result = GameResultModel.Loss;
		return new TournamentGameModel(playerTournament, roundNumber, opponent.PlayerName, result,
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
