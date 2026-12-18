namespace Notelo.Logic.Services.Database.Repositories;

using Notelo.Logic.Models;

internal interface IRoundResultsWithoutOpponentRepository
{
	Task<List<RoundResultWithoutOpponentModel>> GetAllAsync(uint tournamentId, uint roundId);
	Task<uint> SaveAsync(RoundResultWithoutOpponentModel result);
	Task DeleteAsync(uint tournamentId, uint roundId, uint resultId);
}
