namespace Notelo.Logic.Services.Database.Models;

public class PlayerIdentifierDb
{
	public PlayerIdentifierDb()
	{
		Identifier = string.Empty;
	}

	public uint Id { get; set; }
	public uint PlayerId { get; set; }
	public uint FederationId { get; set; }
	public string Identifier { get; set; }
}
