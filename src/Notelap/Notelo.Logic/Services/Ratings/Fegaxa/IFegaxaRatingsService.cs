namespace Notelo.Logic.Services.Ratings.Fegaxa;

using Notelo.Logic.Models;

public interface IFegaxaRatingsService
{
	Task<decimal?> GetVariationAsync(TournamentGameModel game);
	Task<List<decimal?>> GetVariationAsync(List<TournamentGameModel> games);
}
