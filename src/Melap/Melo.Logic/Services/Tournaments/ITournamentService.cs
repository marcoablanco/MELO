namespace Melo.Logic.Services.Tournaments;

using Melo.Logic.Models;

public interface ITournamentService
{
	Task<PlayerTournamentModel> GetFromLinkAsync(string link, uint profileId, CancellationToken cancellationToken = default);
	Task<PlayerTournamentModel> ReplacePlayerAsync(PlayerTournamentModel replacement, uint existingPlayerTournamentId);
	Task<PlayerTournamentModel> UpdatePlayerTournamentAsync(uint dbPlayerTournamentId, uint profileId, CancellationToken cancellationToken = default);
	Task<PlayerTournamentModel> GetAsync(uint dbPlayerTournamentId);
	Task<List<ResumePlayerTournamentModel>> GetLastQueriesAsync(uint profileId);
	Task<List<ResumePlayerTournamentModel>> SearchAsync(string lastName, string firstName, bool includeUnassociated);
	Task SetTournamentIsFideAsync(uint playerTournamentId, bool? isFide);
	Task SetTimeControlAsync(uint playerTournamentId, TimeSpan gameDuration, TimeSpan gameIncrement);
}