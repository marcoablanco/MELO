namespace Melo.Logic.Services.Database.Models;

public class TournamentGameDb
{
	public TournamentGameDb()
	{
		Opponent = string.Empty;
	}

	public uint Id { get; set; }
	public uint PlayerTournamentId { get; set; }
	public int Round { get; set; }
	public string Opponent { get; set; }
	public GameResultDb? Result { get; set; }
	public int? OpponentFideRating { get; set; }
	public int? OpponentNationalRating { get; set; }
	public decimal? FideRatingChange { get; set; }
	public decimal? NationalRatingChange { get; set; }
}
