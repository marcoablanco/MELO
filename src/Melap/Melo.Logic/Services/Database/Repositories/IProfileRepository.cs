namespace Melo.Logic.Services.Database.Repositories;

using Melo.Logic.Models;

internal interface IProfileRepository
{
	Task<ProfileModel> CreateAsync(string name);

	Task<ProfileModel?> GetProfileAsync(uint? profileId);

	Task<List<ProfileModel>> GetAllAsync();

	Task<ProfileModel?> GetActiveAsync();

	Task RenameAsync(uint profileId, string name);

	Task SetActiveAsync(uint profileId);
}
