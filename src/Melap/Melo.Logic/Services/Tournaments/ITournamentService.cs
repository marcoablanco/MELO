namespace Melo.Logic.Services.Tournaments;

using Melo.Logic.Models;

public interface ITournamentService
{
	Task<PlayerTournamentModel> GetFromLinkAsync(string link, uint profileId, CancellationToken cancellationToken = default);
	Task<PlayerTournamentModel> UpdatePlayerTournamentAsync(uint dbPlayerTournamentId, uint profileId, CancellationToken cancellationToken = default);
	Task<List<ResumePlayerTournamentModel>> GetLastQueriesAsync(uint profileId);
}