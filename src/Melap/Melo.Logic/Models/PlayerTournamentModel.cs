namespace Melo.Logic.Models;

public class PlayerTournamentModel
{
	public PlayerTournamentModel(uint id, uint profileId, uint tournamentId, string tournamentName,
								 string playerName, string url, DateTimeOffset updatedAt)
	{
		Id = id;
		ProfileId = profileId;
		TournamentId = tournamentId;
		TournamentName = tournamentName;
		PlayerName = playerName;
		Url = url;
		UpdatedAt = updatedAt;
	}

	public uint Id { get; }
	public uint ProfileId { get; }
	public uint TournamentId { get; }
	public string TournamentName { get; }
	public string PlayerName { get; }
	public string Url { get; }
	public DateTimeOffset UpdatedAt { get; }
}
