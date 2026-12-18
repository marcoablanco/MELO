namespace Notelo.Logic.Services.Database.Models;

using Notelo.Logic.Models;

public class FederationDb
{
	public const uint FideId = FederationModel.FideId;
	public const uint FadaId = FederationModel.FadaId;
	public const uint FegaxaId = FederationModel.FegaxaId;
	public FederationDb()
	{
		Name = string.Empty;
	}

	public uint Id { get; set; }
	public string Name { get; set; }
}
