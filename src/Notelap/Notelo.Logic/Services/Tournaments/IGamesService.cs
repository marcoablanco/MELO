namespace Notelo.Logic.Services.Tournaments;

using Notelo.Logic.Models;

public interface IGamesService
{
	Task<List<GameModel>> GetAllAsync(uint tournamentId, uint roundId);
	Task<uint> SaveAsync(GameModel game);
	Task DeleteAsync(uint tournamentId, uint roundId, uint gameId);
}
