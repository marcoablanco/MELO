namespace Melo.Logic.Services.Database.Models;

public class ProfileDb
{
	public ProfileDb(string name)
	{
		Name = name;
		CreatedAt = DateTimeOffset.UtcNow;
	}

	public uint Id { get; set; }

	public DateTimeOffset CreatedAt { get; set; }

	public bool IsActive { get; set; }

	public string Name { get; set; }
}
