namespace Melo.Logic.Services.Database.Repositories;

using Melo.Logic.Services.Database.Models;

internal interface IPlayerTournamentRepository
{
	Task<TournamentDb> CreateTournamentAsync(string name, string url, DateTimeOffset updatedAt);
	Task<PlayerTournamentDb> CreatePlayerTournamentAsync(
		uint profileId, uint tournamentId, string playerName, string url, DateTimeOffset updatedAt);
	Task<List<PlayerTournamentDb>> GetRecentAsync(uint profileId, int limit);
	Task<PlayerTournamentDb> GetAsync(uint id);
}
