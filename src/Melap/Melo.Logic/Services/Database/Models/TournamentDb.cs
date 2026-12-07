namespace Melo.Logic.Services.Database.Models;

public class TournamentDb
{
	public TournamentDb()
	{
		ChrTournamentId = string.Empty;
		TournamentName = string.Empty;
	}

	public uint Id { get; set; }
	public string ChrTournamentId { get; set; }
	public string TournamentName { get; set; }
	public bool? IsFide { get; set; }
	public TimeSpan? GameDuration { get; set; }
	public TimeSpan? GameIncrement { get; set; }
	public int? NationalKFactor { get; set; }
}
