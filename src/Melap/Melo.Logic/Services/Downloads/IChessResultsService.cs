namespace Melo.Logic.Services.Downloads;

using Melo.Logic.Models;

public interface IChessResultsService
{
	Task<PlayerTournamentModel> GetAsync(string url, CancellationToken cancellationToken = default);
}
