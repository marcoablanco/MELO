namespace Melo.Logic.Models;

public class ResumePlayerTournamentModel
{
	private KeyValuePair<int, int?> eloFide;
	private KeyValuePair<int, int?> eloNational;

	private ResumePlayerTournamentModel(uint dbId, string tournamentName, string playerName, DateOnly? startTournamentDate, DateTimeOffset updatedAt, bool? isFide, KeyValuePair<int, int?>? eloFide, KeyValuePair<int, int?>? eloNational)
	{
		DbId = dbId;
		TournamentName = tournamentName;
		PlayerName = playerName;
		StartTournamentDate = startTournamentDate;
		UpdatedAt = updatedAt;
		IsFide = isFide;
		EloFide = eloFide;
		EloNational = eloNational;
	}

	public uint DbId { get; }
	public string TournamentName { get; }
	public DateOnly? StartTournamentDate { get; }
	public string PlayerName { get; }
	public DateTimeOffset UpdatedAt { get; }
	public bool? IsFide { get; }
	public KeyValuePair<int, int?>? EloFide { get; }
	public KeyValuePair<int, int?>? EloNational { get; }

	public static ResumePlayerTournamentModel From(uint dbId, string tournamentName, string playerName, DateOnly? startTournamentDate, DateTimeOffset updatedAt, bool? isFide, KeyValuePair<int, int?>? eloFide, KeyValuePair<int, int?>? eloNational)
	{
		return new ResumePlayerTournamentModel(dbId, tournamentName, playerName, startTournamentDate, updatedAt, isFide, eloFide, eloNational);
	}
}