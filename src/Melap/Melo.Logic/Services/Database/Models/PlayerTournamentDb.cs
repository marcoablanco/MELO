namespace Melo.Logic.Services.Database.Models;

public class PlayerTournamentDb
{
	public PlayerTournamentDb(uint profileId, uint tournamentId, string playerName, string url, DateTimeOffset updatedAt)
	{
		ProfileId = profileId;
		TournamentId = tournamentId;
		PlayerName = playerName;
		Url = url;
		UpdatedAt = updatedAt;
		Tournament = null!;
	}

	public uint Id { get; set; }
	public uint ProfileId { get; set; }
	public uint TournamentId { get; set; }
	public string PlayerName { get; set; }
	public string Url { get; set; }
	public DateTimeOffset UpdatedAt { get; set; }
	public TournamentDb Tournament { get; set; }
}
