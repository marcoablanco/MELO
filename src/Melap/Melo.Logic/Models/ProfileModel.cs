namespace Melo.Logic.Models;

public sealed class ProfileModel
{
	public ProfileModel(uint id, string name, bool isActive, DateTimeOffset createdAt)
	{
		Id = id;
		Name = name;
		IsActive = isActive;
		CreatedAt = createdAt;
	}

	public uint Id { get; }
	public string Name { get; }
	public bool IsActive { get; }
	public DateTimeOffset CreatedAt { get; }
}
