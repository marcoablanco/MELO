namespace Melo.Logic.Services;

using Models;

public interface IPlayerSearchService
{
	Task<PlayerSearchResultModel> SearchBySurnameAsync(string surname, CancellationToken cancellationToken = default);

	Task<PlayerSearchResultModel> SearchByFideIdAsync(string fideId, CancellationToken cancellationToken = default);
}
