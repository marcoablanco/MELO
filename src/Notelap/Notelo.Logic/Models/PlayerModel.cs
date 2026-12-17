namespace Notelo.Logic.Models;

public class PlayerModel
{
	public PlayerModel()
	{
		Name = string.Empty;
		FideKFactor = 20;
		Identifiers = new List<PlayerIdentifierModel>();
	}

	public uint Id { get; set; }
	public string Name { get; set; }
	public int? BirthYear { get; set; }
	public string? Gender { get; set; }
	public string? Club { get; set; }
	public int FideKFactor { get; set; }
	public bool IsFavorite { get; set; }
	public List<PlayerIdentifierModel> Identifiers { get; set; }
}
