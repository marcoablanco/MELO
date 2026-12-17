namespace Notelo.Logic.Services.Database.Models;

public class PlayerDb
{
	public PlayerDb()
	{
		Name = string.Empty;
		FideKFactor = 20;
	}

	public uint Id { get; set; }
	public string Name { get; set; }
	public int? BirthYear { get; set; }
	public string? Gender { get; set; }
	public string? Club { get; set; }
	public int FideKFactor { get; set; }
	public bool IsFavorite { get; set; }
}
