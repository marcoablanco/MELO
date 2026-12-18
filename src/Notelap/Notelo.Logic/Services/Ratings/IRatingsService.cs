namespace Notelo.Logic.Services.Ratings;

using Notelo.Logic.Models;

public interface IRatingsService
{
	Task<decimal?> GetVariationAsync(TournamentGameModel game);
	Task<List<decimal?>> GetVariationAsync(List<TournamentGameModel> games);
}