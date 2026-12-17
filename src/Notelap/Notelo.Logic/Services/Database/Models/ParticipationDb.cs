namespace Notelo.Logic.Services.Database.Models;

public class ParticipationDb
{
	public uint Id { get; set; }
	public uint TournamentId { get; set; }
	public uint? PlayerId { get; set; }
	public string? AnonymousName { get; set; }
	public string? Club { get; set; }
	public int? FideRating { get; set; }
	public int? FadaRating { get; set; }
	public int? FideKFactor { get; set; }
	public int? FadaKFactor { get; set; }
}
