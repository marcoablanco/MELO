namespace Melo.Logic.Services.Profiles;

using Melo.Logic.Models;

public interface IProfileService
{
	Task<ProfileModel> CreateAsync(string name);
	Task<ProfileModel> GetProfileAsync(uint? profileId);
	Task<IReadOnlyList<ProfileModel>> GetAllAsync();
	Task<ProfileModel?> GetActiveAsync();
	Task RenameAsync(uint profileId, string name);
	Task SetActiveAsync(uint profileId);
}
