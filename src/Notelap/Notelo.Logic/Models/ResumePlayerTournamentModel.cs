namespace Notelo.Logic.Models;

public class ResumePlayerTournamentModel
{
	private ResumePlayerTournamentModel(uint dbId, string tournamentName, string playerName, DateOnly? startTournamentDate, DateTimeOffset updatedAt, bool? isFide, KeyValuePair<int, decimal?>? eloFide, KeyValuePair<int, decimal?>? eloNational)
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
	public KeyValuePair<int, decimal?>? EloFide { get; }
	public KeyValuePair<int, decimal?>? EloNational { get; }

	public static ResumePlayerTournamentModel From(uint dbId, string tournamentName, string playerName, DateOnly? startTournamentDate, DateTimeOffset updatedAt, bool? isFide, int? fideRating, decimal? fideRatingChange, int? nationalRating, List<decimal?> nationalChanges)
	{
		decimal? nationalChange = null;
		if (nationalChanges.Any(change => change.HasValue))
			nationalChange = nationalChanges.Sum();

		KeyValuePair<int, decimal?>? eloFide = null;
		if (fideRating.HasValue)
			eloFide = new KeyValuePair<int, decimal?>(fideRating.Value, fideRatingChange);

		KeyValuePair<int, decimal?>? eloNational = null;
		if (nationalRating.HasValue)
			eloNational = new KeyValuePair<int, decimal?>(nationalRating.Value, nationalChange);

		return new ResumePlayerTournamentModel(dbId, tournamentName, playerName, startTournamentDate, updatedAt, isFide, eloFide, eloNational);
	}
}