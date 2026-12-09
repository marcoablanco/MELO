namespace Melo.Logic.Services.Ratings;

using Melo.Logic.Models;
using Melo.Logic.Services.Database.Repositories;
using Microsoft.Extensions.DependencyInjection;

public class RatingsService : IRatingsService
{
	private readonly IPlayerTournamentRepository playerTournamentRepository;

	public RatingsService(IServiceProvider serviceProvider)
	{
		playerTournamentRepository = serviceProvider.GetRequiredService<IPlayerTournamentRepository>();
	}

	public int? GetNationalKFactor(TimeSpan gameDuration, TimeSpan gameIncrement)
	{
		ArgumentOutOfRangeException.ThrowIfLessThan(gameDuration, TimeSpan.Zero);
		ArgumentOutOfRangeException.ThrowIfLessThan(gameIncrement, TimeSpan.Zero);

		var totalTicks = (decimal)gameDuration.Ticks + (decimal)gameIncrement.Ticks * 60;
		if (totalTicks >= TimeSpan.FromMinutes(60).Ticks)
			return 30;
		if (totalTicks >= TimeSpan.FromMinutes(21).Ticks)
			return 15;
		if (totalTicks >= TimeSpan.FromMinutes(11).Ticks)
			return 10;
		if (totalTicks >= TimeSpan.FromMinutes(3).Ticks)
			return 5;
		return null;
	}

	public async Task<decimal?> GetVariationAsync(TournamentGameModel game)
	{
		game.EnsureNotNull();
		var games = new List<TournamentGameModel>();
		games.Add(game);
		var variations = await GetVariationAsync(games);
		return variations[0];
	}

	public async Task<List<decimal?>> GetVariationAsync(List<TournamentGameModel> games)
	{
		games.EnsureNotNull();
		var calculatedGames = new List<TournamentGameModel>();
		foreach (var game in games)
		{
			game.EnsureNotNull();
			var calculatedGame = new TournamentGameModel(game.PlayerTournament, game.Round, game.Opponent, game.Result, game.OpponentFideRating, game.OpponentNationalRating, game.FideRatingChange)
			{
				NationalRatingChange = CalculateVariation(game)
			};
			calculatedGames.Add(calculatedGame);
		}

		await playerTournamentRepository.SaveNationalRatingChangesAsync(calculatedGames);
		for (var index = 0; index < games.Count; index++)
		{
			var game = games[index];
			game.NationalRatingChange = calculatedGames[index].NationalRatingChange;
		}

		return games.Select(game => game.NationalRatingChange).ToList();
	}

	private decimal? CalculateVariation(TournamentGameModel game)
	{
		var kFactor = game.PlayerTournament.NationalKFactor;
		var playerRating = game.PlayerTournament.NationalRating; 
		var opponentRating = game.OpponentNationalRating;
		if (!kFactor.HasValue || !playerRating.HasValue || !opponentRating.HasValue || game.Result is null)
			return null;

		if (playerRating == 0 || opponentRating == 0)
			return null;

		return CalculateRatingVariation(playerRating.Value, opponentRating.Value, game.Result, kFactor.Value);
	}

	private decimal CalculateRatingVariation(int rating, int opponentRating, GameResultModel result, int kFactor)
	{
		rating.EnsureThatIsPositive();
		opponentRating.EnsureThatIsPositive();
		kFactor.EnsureThatIsPositive();
		result.EnsureNotNull();

		var difference = Math.Clamp((long)rating - opponentRating, -400, 400);
		var expectedScore = 1d / (1d + Math.Pow(10d, -difference / 400d));
		var variation = kFactor * (result.Points - expectedScore);
		return (decimal)variation;
	}
}
