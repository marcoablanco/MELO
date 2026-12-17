namespace Notelo.Logic.Models;

public class ParticipationModel
{
	public ParticipationModel()
	{
		PlayerName = string.Empty;
	}

	public uint Id { get; set; }
	public uint TournamentId { get; set; }
	public uint? PlayerId { get; set; }
	public string PlayerName { get; set; }
	public string? Club { get; set; }
	public int? FideRating { get; set; }
	public int? FadaRating { get; set; }
	public int? FideKFactor { get; set; }
	public int? FadaKFactor { get; set; }
	public decimal? FideRatingChange { get; set; }
	public decimal? FadaRatingChange { get; set; }
}
