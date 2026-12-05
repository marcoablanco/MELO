namespace Melo.Logic.Models;

public class TournamentGameModel
{
	public TournamentGameModel(int round, string opponent, string result,
							   int? opponentFideRating = null, int? opponentNationalRating = null)
	{
		Round = round;
		Opponent = opponent;
		Result = result;
		OpponentFideRating = opponentFideRating;
		OpponentNationalRating = opponentNationalRating;
	}

	public int Round { get; }
	public string Opponent { get; }
	public string Result { get; }
	public int? OpponentFideRating { get; }
	public int? OpponentNationalRating { get; }
}
