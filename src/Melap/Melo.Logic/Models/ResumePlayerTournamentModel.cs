namespace Melo.Logic.Models;

public class ResumePlayerTournamentModel
{
	private ResumePlayerTournamentModel(uint dbId, string tournamentName, string playerName, DateOnly? startTournamentDate)
	{
		DbId = dbId;
		TournamentName = tournamentName;
		PlayerName = playerName;
		StartTournamentDate = startTournamentDate;
	}

	public uint DbId { get; set; }
	public string TournamentName { get; set; }
	public DateOnly? StartTournamentDate { get; set; }
	public string PlayerName { get; set; }

	public static ResumePlayerTournamentModel From(uint dbId, string tournamentName, string playerName, DateOnly? startTournamentDate)
	{
		return new ResumePlayerTournamentModel(dbId, tournamentName, playerName, startTournamentDate);
	}
}