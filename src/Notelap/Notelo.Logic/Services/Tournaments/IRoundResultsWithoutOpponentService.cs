namespace Notelo.Logic.Services.Tournaments;

using Notelo.Logic.Models;

public interface IRoundResultsWithoutOpponentService
{
	decimal GetSuggestedPoints(RoundResultWithoutOpponentTypeEnum type);
	Task<List<RoundResultWithoutOpponentModel>> GetAllAsync(uint tournamentId, uint roundId);
	Task<uint> SaveAsync(RoundResultWithoutOpponentModel result);
	Task DeleteAsync(uint tournamentId, uint roundId, uint resultId);
}
