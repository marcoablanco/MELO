namespace Notelo.Logic.Services.Tournaments;

using Notelo.Logic.Models;

public interface ITournamentsService
{
	Task<List<TournamentModel>> SearchAsync(string? name);
	Task<List<ResumeTournamentModel>> GetResumesAsync();
	Task<List<FederationModel>> GetNationalFederationsAsync();
	Task<TournamentModel> GetAsync(uint id);
	Task<uint> SaveAsync(TournamentModel tournament);
	Task DeleteAsync(uint id);
}
