namespace Notelo.Logic.Services.Ratings.Fide;

using Notelo.Logic.Models;

internal class FideRatingsService : IFideRatingsService
{
	private readonly int[] ratingDifferenceUpperBounds =
	[
		3, 10, 17, 25, 32, 39, 46, 53, 61, 68, 76, 83, 91, 98, 106, 113, 121,
		129, 137, 145, 153, 162, 170, 179, 188, 197, 206, 215, 225, 235,
		245, 256, 267, 278, 290, 302, 315, 328, 344, 357, 374, 391, 411,
		432, 456, 484, 517, 559, 619, 735
	];

	public FideRatingsService(IServiceProvider serviceProvider)
	{
	}

	public Task<decimal?> GetVariationAsync(TournamentGameModel game)
	{
		game.EnsureNotNull();
		var variation = CalculateVariation(game);
		game.FideRatingChange = variation;
		return Task.FromResult(variation);
	}

	public Task<List<decimal?>> GetVariationAsync(List<TournamentGameModel> games)
	{
		games.EnsureNotNull();
		var variations = new List<decimal?>();
		foreach (var game in games)
		{
			game.EnsureNotNull();
			variations.Add(CalculateVariation(game));
		}

		for (var index = 0; index < games.Count; index++)
			games[index].FideRatingChange = variations[index];
		return Task.FromResult(variations);
	}

	private decimal? CalculateVariation(TournamentGameModel game)
	{
		var player = game.PlayerTournament;
		var rating = player.FideRating;
		var opponentRating = game.OpponentFideRating;
		player.FideKFactor.EnsureThat(value => value >= 0, "The FIDE K factor must be non-negative.");
		rating.EnsureThat(value => value is not < 0, "The player rating must be non-negative.");
		opponentRating.EnsureThat(value => value is not < 0, "The opponent rating must be non-negative.");
		if (!rating.HasValue || !opponentRating.HasValue || rating == 0 || opponentRating == 0 || game.Result is null)
			return null;

		if (player.StartDate.HasValue && player.StartDate.Value < new DateOnly(2024, 3, 1))
			throw new NotSupportedException("FIDE rating regulations before March 2024 are not supported.");
		var difference = (long)rating.Value - opponentRating.Value;
		var absoluteDifference = Math.Abs(difference);
		if (absoluteDifference > 400)
		{
			if (!player.StartDate.HasValue)
				throw new InvalidOperationException("The tournament start date is required for rating differences above 400.");
			if (player.StartDate.Value < new DateOnly(2025, 10, 1) || rating.Value < 2650)
				absoluteDifference = 400;
		}

		var index = Array.FindIndex(ratingDifferenceUpperBounds, bound => absoluteDifference <= bound);
		var higherProbability = index < 0 ? 1m : 0.50m + index * 0.01m;
		var expectedScore = difference >= 0 ? higherProbability : 1m - higherProbability;
		return player.FideKFactor * ((decimal)game.Result.Points - expectedScore);
	}
}
