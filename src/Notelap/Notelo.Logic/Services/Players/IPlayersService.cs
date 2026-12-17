namespace Notelo.Logic.Services.Players;

using Notelo.Logic.Models;

public interface IPlayersService
{
	Task<List<PlayerModel>> SearchAsync(string? name);
	Task<List<PlayerModel>> FindByIdentifierAsync(uint federationId, string identifier);
	Task<List<ResumeTournamentModel>> GetTournamentResumesAsync(uint playerId);
	Task<List<PlayerRatingHistoryModel>> GetRatingHistoryAsync(uint playerId);
	Task<PlayerModel> GetAsync(uint id);
	Task<uint> SaveAsync(PlayerModel player);
	Task DeleteAsync(uint id);
}
