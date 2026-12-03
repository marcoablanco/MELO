namespace Melo.Logic.Services.Database;

public interface IDatabaseService
{
	Task MigrateAsync(CancellationToken cancellationToken = default);
}
