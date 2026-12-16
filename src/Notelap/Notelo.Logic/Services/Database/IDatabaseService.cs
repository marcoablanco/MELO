namespace Notelo.Logic.Services.Database;

public interface IDatabaseService
{
	Task MigrateAsync();
}
