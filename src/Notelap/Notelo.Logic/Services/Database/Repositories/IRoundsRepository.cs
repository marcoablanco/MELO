namespace Notelo.Logic.Services.Database.Repositories;

using Notelo.Logic.Models;

internal interface IRoundsRepository
{
	Task<List<RoundModel>> GetAllAsync(uint tournamentId);
	Task<RoundModel?> GetAsync(uint tournamentId, uint roundId);
	Task<uint> SaveAsync(RoundModel round);
	Task DeleteAsync(uint tournamentId, uint roundId);
}
