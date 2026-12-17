namespace Notelo.Logic.Services.Database.Repositories;

using Notelo.Logic.Models;

internal interface ITournamentParticipationsRepository
{
	Task<List<ParticipationModel>> GetAllAsync(uint tournamentId);
	Task<ParticipationModel?> GetAsync(uint tournamentId, uint participationId);
	Task<ParticipationModel> CreateAsync(uint tournamentId, uint? playerId);
	Task<bool> HasPlayerAsync(uint tournamentId, uint playerId, uint? excludeParticipationId);
	Task<uint> SaveAsync(ParticipationModel participation);
	Task MakeAnonymousAsync(uint tournamentId, uint participationId);
}
