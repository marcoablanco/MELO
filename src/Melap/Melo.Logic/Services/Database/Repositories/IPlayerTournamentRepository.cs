namespace Melo.Logic.Services.Database.Repositories;

using Melo.Logic.Services.Database.Models;

internal interface IPlayerTournamentRepository
{
	Task<PlayerTournamentDb> GetAsync(uint id);
	Task<PlayerTournamentDb> SaveOrUpdateAsync(PlayerTournamentDb tournamentToDb);
}
