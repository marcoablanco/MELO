namespace Notelo.Logic.Models;

public class PlayerRatingHistoryModel
{
	public PlayerRatingHistoryModel(uint tournamentId,
									string tournamentName,
									DateOnly startDate,
									int? fideRating,
									int? fadaRating)
	{
		TournamentId = tournamentId;
		TournamentName = tournamentName.EnsureNotNullOrEmpty();
		StartDate = startDate;
		FideRating = fideRating;
		FadaRating = fadaRating;
	}

	public uint TournamentId { get; }
	public string TournamentName { get; }
	public DateOnly StartDate { get; }
	public int? FideRating { get; }
	public int? FadaRating { get; }
}