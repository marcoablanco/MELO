namespace Notelo.Logic.Services.Tournaments;

using Notelo.Logic.Models;

public interface ITournamentParticipationsService
{
	Task<List<ParticipationModel>> GetAllAsync(uint tournamentId);
	Task<ParticipationModel> GetAsync(uint tournamentId, uint? participationId, uint? playerId);
	Task<uint> SaveAsync(ParticipationModel participation);
	Task MakeAnonymousAsync(uint tournamentId, uint participationId);
}
