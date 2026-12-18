namespace Notelo.Logic.Services.Database.Repositories;

using Notelo.Logic.Models;

internal interface IGamesRepository
{
	Task<List<GameModel>> GetAllAsync(uint tournamentId, uint roundId);
	Task<uint> SaveAsync(GameModel game);
	Task DeleteAsync(uint tournamentId, uint roundId, uint gameId);
}
