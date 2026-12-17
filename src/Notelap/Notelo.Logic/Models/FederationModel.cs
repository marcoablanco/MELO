namespace Notelo.Logic.Models;

public class FederationModel
{
	public const uint FadaId = 2;

	public FederationModel(uint id, string name)
	{
		Id = id;
		Name = name;
	}

	public uint Id { get; set; }
	public string Name { get; set; }
}
