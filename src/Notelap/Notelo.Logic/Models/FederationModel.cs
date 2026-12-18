namespace Notelo.Logic.Models;

public class FederationModel
{
	public const uint FideId = 1;
	public const uint FadaId = 2;
	public const uint FegaxaId = 3;

	public FederationModel(uint id, string name)
	{
		Id = id;
		Name = name;
	}

	public uint Id { get; set; }
	public string Name { get; set; }
}
