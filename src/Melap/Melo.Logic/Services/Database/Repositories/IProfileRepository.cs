namespace Melo.Logic.Services.Database.Repositories;

using Melo.Logic.Services.Database.Models;

internal interface IProfileRepository
{
	Task<ProfileDb> CreateAsync(string name);

	Task<ProfileDb?> GetProfileAsync(uint? profileId);

	Task<IReadOnlyList<ProfileDb>> GetAllAsync();

	Task<ProfileDb?> GetActiveAsync();

	Task RenameAsync(uint profileId, string name);

	Task SetActiveAsync(uint profileId);
}
