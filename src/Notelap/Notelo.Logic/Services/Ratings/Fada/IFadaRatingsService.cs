namespace Notelo.Logic.Services.Ratings.Fada;

using Notelo.Logic.Models;

public interface IFadaRatingsService
{
	int? GetNationalKFactor(TimeSpan gameDuration, TimeSpan gameIncrement);
	Task<decimal?> GetVariationAsync(TournamentGameModel game);
	Task<List<decimal?>> GetVariationAsync(List<TournamentGameModel> games);
}
