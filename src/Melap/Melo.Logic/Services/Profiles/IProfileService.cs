namespace Melo.Logic.Services.Profiles;

using Models;

public interface IProfileService
{
	Task<ProfileModel> CreateAsync(string name, CancellationToken cancellationToken = default);
	Task<IReadOnlyList<ProfileModel>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<ProfileModel?> GetActiveAsync(CancellationToken cancellationToken = default);
	Task RenameAsync(uint profileId, string name, CancellationToken cancellationToken = default);
	Task SetActiveAsync(uint profileId, CancellationToken cancellationToken = default);
}
