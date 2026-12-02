namespace Melo.Logic.Repositories;

public class DatabaseSettings
{
	public DatabaseSettings(string dbPath)
	{
		DbPath = dbPath;
	}

	public string DbPath { get; }
}
