namespace Notelo.Logic.Models;

public class RoundResultWithoutOpponentModel
{
	public uint Id { get; set; }
	public uint TournamentId { get; set; }
	public uint RoundId { get; set; }
	public uint ParticipationId { get; set; }
	public RoundResultWithoutOpponentTypeEnum Type { get; set; }
	public string? Reason { get; set; }
	public decimal Points { get; set; }
	public bool? WasPlayed { get; set; }
	public bool? Absent { get; set; }
}
