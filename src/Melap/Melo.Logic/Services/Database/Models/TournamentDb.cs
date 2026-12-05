namespace Melo.Logic.Services.Database.Models;

public class TournamentDb
{
	public TournamentDb(string name, string url, DateTimeOffset updatedAt)
	{
		Name = name;
		Url = url;
		UpdatedAt = updatedAt;
	}

	public uint Id { get; set; }
	public string Name { get; set; }
	public string Url { get; set; }
	public DateTimeOffset UpdatedAt { get; set; }
}
