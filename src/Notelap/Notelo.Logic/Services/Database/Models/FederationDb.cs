namespace Notelo.Logic.Services.Database.Models;

using Notelo.Logic.Models;

public class FederationDb
{
	public const uint FideId = 1;
	public const uint FadaId = FederationModel.FadaId;
	public const uint FegaxaId = 3;
	public FederationDb()
	{
		Name = string.Empty;
	}

	public uint Id { get; set; }
	public string Name { get; set; }
}
