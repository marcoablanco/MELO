namespace Notelo.Logic.Services.Ratings.Fide;

using Notelo.Logic.Models;

public interface IFideRatingsService
{
	Task<decimal?> GetVariationAsync(TournamentGameModel game);
	Task<List<decimal?>> GetVariationAsync(List<TournamentGameModel> games);
}
