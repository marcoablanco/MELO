namespace Melo.Logic.Services.Database.Repositories;

using Models;

internal interface IProfileRepository
{
	Task<ProfileDb> CreateAsync(string name, CancellationToken cancellationToken = default);

	Task<IReadOnlyList<ProfileDb>> GetAllAsync(CancellationToken cancellationToken = default);

	Task<ProfileDb?> GetActiveAsync(CancellationToken cancellationToken = default);

	Task RenameAsync(uint profileId, string name, CancellationToken cancellationToken = default);

	Task SetActiveAsync(uint profileId, CancellationToken cancellationToken = default);
}
