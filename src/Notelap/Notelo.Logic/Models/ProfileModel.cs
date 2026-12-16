namespace Notelo.Logic.Models;

public class ProfileModel
{
	public ProfileModel(uint dbProfileId, string name, bool isActive, DateTimeOffset createdAt)
	{
		DbProfileId = dbProfileId;
		Name = name;
		IsActive = isActive;
		CreatedAt = createdAt;
	}

	public uint DbProfileId { get; }
	public string Name { get; }
	public bool IsActive { get; }
	public DateTimeOffset CreatedAt { get; }
}
