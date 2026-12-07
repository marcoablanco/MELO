namespace Melo.Logic.Services.Database.Models;

public class PlayerTournamentDb
{
	public PlayerTournamentDb()
	{
		Tournament = new TournamentDb();
		PlayerName = string.Empty;
		ChrUrl = string.Empty;
		Games = new List<TournamentGameDb>();
	}

	public uint Id { get; set; }
	public uint? ProfileId { get; set; }
	public uint TournamentId { get; set; }
	public TournamentDb Tournament { get; set; }
	public string? ChrPlayerNumber { get; set; }
	public string PlayerName { get; set; }
	public string ChrUrl { get; set; }
	public int? FideRating { get; set; }
	public int? NationalRating { get; set; }
	public decimal? FideRatingChange { get; set; }
	public decimal? NationalRatingChange { get; set; }
	public DateOnly? StartDate { get; set; }
	public DateOnly? EndDate { get; set; }
	public string? Location { get; set; }
	public List<TournamentGameDb> Games { get; set; }
	public DateTimeOffset UpdatedAt { get; set; }
}
