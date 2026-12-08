namespace Melo.Logic.Services.Database.Repositories;

using Melo.Logic.Models;

internal interface IPlayerTournamentRepository
{
	Task<PlayerTournamentModel> GetAsync(uint id);
	Task<List<ResumePlayerTournamentModel>> GetLastQueriesAsync(uint profileId, int quantity);
	Task<List<ResumePlayerTournamentModel>> SearchAsync(string lastName, string firstName, bool includeUnassociated);
	Task SetTournamentIsFideAsync(uint playerTournamentId, bool? isFide);
	Task SetTimeControlAsync(uint playerTournamentId, TimeSpan gameDuration, TimeSpan gameIncrement);
	Task SaveNationalRatingChangesAsync(List<TournamentGameModel> games);
	Task<PlayerTournamentModel?> GetForProfileAsync(string tournamentId, uint profileId);

	Task<PlayerTournamentModel> SaveOrUpdateAsync(PlayerTournamentModel tournament, uint? replacedPlayerTournamentId = null);
}
