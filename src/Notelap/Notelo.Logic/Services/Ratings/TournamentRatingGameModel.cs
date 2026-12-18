namespace Notelo.Logic.Services.Ratings;

using Notelo.Logic.Models;

internal class TournamentRatingGameModel
{
	public TournamentRatingGameModel()
	{
		Game = new GameModel();
	}

	public GameModel Game { get; set; }
	public int RoundNumber { get; set; }
	public decimal? FirstFideChange { get; set; }
	public decimal? SecondFideChange { get; set; }
	public decimal? FirstFadaChange { get; set; }
	public decimal? SecondFadaChange { get; set; }
}
