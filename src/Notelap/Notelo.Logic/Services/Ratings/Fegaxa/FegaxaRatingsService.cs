namespace Notelo.Logic.Services.Ratings.Fegaxa;

using Notelo.Logic.Models;

internal class FegaxaRatingsService : IFegaxaRatingsService
{
	public FegaxaRatingsService(IServiceProvider serviceProvider)
	{
	}

	public Task<decimal?> GetVariationAsync(TournamentGameModel game)
	{
		return Task.FromException<decimal?>(new NotSupportedException("FEGAXA rating calculations are not implemented."));
	}

	public Task<List<decimal?>> GetVariationAsync(List<TournamentGameModel> games)
	{
		return Task.FromException<List<decimal?>>(new NotSupportedException("FEGAXA rating calculations are not implemented."));
	}
}
