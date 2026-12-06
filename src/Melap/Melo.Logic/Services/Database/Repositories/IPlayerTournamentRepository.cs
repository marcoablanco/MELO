namespace Melo.Logic.Services.Database.Repositories;

using Melo.Logic.Models;

internal interface IPlayerTournamentRepository
{
	Task<PlayerTournamentModel> GetAsync(uint id);
	Task<List<ResumePlayerTournamentModel>> GetLastQueriesAsync(uint profileId, int quantity);


	Task<PlayerTournamentModel> SaveOrUpdateAsync(PlayerTournamentModel tournament);
}
