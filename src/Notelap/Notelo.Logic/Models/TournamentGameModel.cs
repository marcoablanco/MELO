namespace Notelo.Logic.Models;

public class TournamentGameModel
{
	public TournamentGameModel(PlayerTournamentModel playerTournament, int round, string opponent, GameResultModel? result, int? opponentFideRating = null, int? opponentNationalRating = null, decimal? fideRatingChange = null)
	{
		PlayerTournament = playerTournament.EnsureNotNull();
		Round = round;
		Opponent = opponent;
		Result = result;
		OpponentFideRating = opponentFideRating;
		OpponentNationalRating = opponentNationalRating;
		FideRatingChange = fideRatingChange;
	}

	public int Round { get; }
	public PlayerTournamentModel PlayerTournament { get; }
	public string Opponent { get; }
	public GameResultModel? Result { get; }
	public int? OpponentFideRating { get; }
	public int? OpponentNationalRating { get; }
	public decimal? FideRatingChange { get; set; }
	public decimal? NationalRatingChange { get; set; }
}
