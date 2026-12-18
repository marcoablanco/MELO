namespace Notelo.Logic.Services.Database.Models;

public class RoundResultDb
{
	public uint Id { get; set; }
	public uint TournamentId { get; set; }
	public uint RoundId { get; set; }
	public uint ParticipationId { get; set; }
	public uint? GameId { get; set; }
	public GameSideEnum? GameSide { get; set; }
	public string? ByeType { get; set; }
	public decimal? ByePoints { get; set; }
	public string? ByeReason { get; set; }
	public bool? ByeWasPlayed { get; set; }
	public bool? ByeAbsent { get; set; }
	public decimal? FideRatingChange { get; set; }
	public decimal? FadaRatingChange { get; set; }
}
