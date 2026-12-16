namespace Notelo.Logic.Services.Database.Models;

public class GameDb
{
	public uint Id { get; set; }
	public uint RoundId { get; set; }
	public GameOutcomeEnum? Outcome { get; set; }
	public bool? WasPlayed { get; set; }
	public bool? FirstAbsent { get; set; }
	public bool? SecondAbsent { get; set; }
	public bool? CountsForFide { get; set; }
	public bool? CountsForFada { get; set; }
}
