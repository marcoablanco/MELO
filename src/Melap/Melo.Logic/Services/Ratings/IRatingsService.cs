namespace Melo.Logic.Services.Ratings;

using Melo.Logic.Models;

public interface IRatingsService
{
	Task<decimal?> GetVariationAsync(TournamentGameModel game);
	Task<List<decimal?>> GetVariationAsync(List<TournamentGameModel> games);
}