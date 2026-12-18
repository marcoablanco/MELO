namespace Notelo.Logic.Services.Tournaments;

using Notelo.Logic.Models;

public interface IRoundsService
{
	Task<List<RoundModel>> GetAllAsync(uint tournamentId);
	Task<RoundModel> GetAsync(uint tournamentId, uint roundId);
	Task<uint> SaveAsync(RoundModel round);
	Task DeleteAsync(uint tournamentId, uint roundId);
}
