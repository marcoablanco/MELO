namespace Melo.Logic.Services.Ratings;

using Melo.Logic.Models;

public interface IRatingsService
{
	int? GetNationalKFactor(TimeSpan gameDuration, TimeSpan gameIncrement);
	Task<decimal?> GetVariationAsync(TournamentGameModel game);
	Task<List<decimal?>> GetVariationAsync(List<TournamentGameModel> games);
}