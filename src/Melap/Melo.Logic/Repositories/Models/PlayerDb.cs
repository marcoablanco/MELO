namespace Melo.Logic.Repositories.Models;

public class PlayerDb
{
	public uint Id { get; set; }

	public uint? NationalId { get; set; }

	public string? Name { get; set; }

	public uint TournamentId { get; set; }
}
