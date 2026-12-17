namespace Notelo.Logic.Services.Database.Repositories;

using Notelo.Logic.Models;

internal interface IPlayersRepository
{
	Task<List<PlayerModel>> SearchAsync(string? name);
	Task<List<PlayerModel>> FindByIdentifierAsync(uint federationId, string identifier);
	Task<List<ResumeTournamentModel>> GetTournamentResumesAsync(uint playerId);
	Task<List<PlayerRatingHistoryModel>> GetRatingHistoryAsync(uint playerId);
	Task<bool> IsIdentifierRequiredAsync(uint playerId, uint federationId);
	Task<PlayerModel?> GetAsync(uint id);
	Task<uint> SaveAsync(PlayerModel player);
	Task DeleteAsync(uint id);
}
