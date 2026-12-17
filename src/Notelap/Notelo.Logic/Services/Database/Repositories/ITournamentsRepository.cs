namespace Notelo.Logic.Services.Database.Repositories;

using Notelo.Logic.Models;

internal interface ITournamentsRepository
{
	Task<List<TournamentModel>> SearchAsync(string? name);
	Task<List<ResumeTournamentModel>> GetResumesAsync();
	Task<List<FederationModel>> GetNationalFederationsAsync();
	Task<TournamentModel?> GetAsync(uint id);
	Task<uint> SaveAsync(TournamentModel tournament);
	Task DeleteAsync(uint id);
}
