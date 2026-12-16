namespace Notelo.Logic.Models;

public class TournamentModel
{
	public TournamentModel()
	{
		Name = string.Empty;
	}

	public uint Id { get; set; }
	public string Name { get; set; }
	public DateOnly StartDate { get; set; }
	public DateOnly? EndDate { get; set; }
	public string? Location { get; set; }
	public TimeSpan? GameDuration { get; set; }
	public TimeSpan? GameIncrement { get; set; }
	public bool IsFide { get; set; }
	public uint? NationalFederationId { get; set; }
	public int? NationalKFactor { get; set; }
}
