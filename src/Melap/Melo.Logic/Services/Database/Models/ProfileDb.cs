namespace Melo.Logic.Services.Database.Models;

public class ProfileDb
{
	public ProfileDb(string name)
	{
		Name = name;
	}

	public uint Id { get; set; }

	public string Name { get; set; }
}
