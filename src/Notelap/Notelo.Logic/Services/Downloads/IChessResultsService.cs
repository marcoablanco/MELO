namespace Notelo.Logic.Services.Downloads;

using Notelo.Logic.Models;

public interface IChessResultsService
{
	Task<PlayerTournamentModel> GetAsync(string url, CancellationToken cancellationToken = default);
}
