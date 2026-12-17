namespace Notelo.Logic.Models;

public class PlayerIdentifierModel
{
	public PlayerIdentifierModel()
	{
		Identifier = string.Empty;
	}

	public uint FederationId { get; set; }
	public string Identifier { get; set; }
	public string? FederationName { get; set; }
}
