namespace Melo.Logic.Services.Tournaments;

using Melo.Logic.Models;

public interface IPlayerTournamentService
{
	Task<uint> CreateTournamentAsync(string name, string url, DateTimeOffset updatedAt);
	Task<PlayerTournamentModel> CreatePlayerTournamentAsync(
		uint profileId, uint tournamentId, string playerName, string url, DateTimeOffset updatedAt);
	Task<IReadOnlyList<PlayerTournamentModel>> GetRecentAsync(uint profileId, int limit);
	Task<PlayerTournamentModel> GetAsync(uint id);
}
