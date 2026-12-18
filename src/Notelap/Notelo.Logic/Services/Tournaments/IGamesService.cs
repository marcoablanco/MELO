namespace Notelo.Logic.Services.Tournaments;

using Notelo.Logic.Models;

public interface IGamesService
{
	Task<List<GameModel>> GetAllAsync(uint tournamentId, uint roundId);
	Task<uint> SaveAsync(GameModel game);
	/// <summary>
	/// Saves a personal game with an unnamed opponent. For a new game, set the opponent's
	/// side to zero; for an edit, provide the existing unnamed opponent's participation ID
	/// or zero to replace the current opponent with a new unnamed participation.
	/// After a successful commit, the game and opponent IDs are assigned to the model,
	/// so the same model can be safely submitted again.
	/// </summary>
	Task<uint> SaveWithAnonymousOpponentAsync(GameModel game, uint personalParticipationId, int? fideRating, int? fadaRating);
	Task DeleteAsync(uint tournamentId, uint roundId, uint gameId);
}
