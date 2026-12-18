namespace Notelo.Logic.Models;

public class GameModel
{
	public uint Id { get; set; }
	public uint TournamentId { get; set; }
	public uint RoundId { get; set; }
	public uint FirstParticipationId { get; set; }
	public uint SecondParticipationId { get; set; }
	public MatchOutcomeEnum? Outcome { get; set; }
	public bool? WasPlayed { get; set; }
	public bool? FirstAbsent { get; set; }
	public bool? SecondAbsent { get; set; }
	public bool? CountsForFide { get; set; }
	public bool? CountsForFada { get; set; }
	public decimal? FirstFideRatingChange { get; set; }
	public decimal? SecondFideRatingChange { get; set; }
	public decimal? FirstFadaRatingChange { get; set; }
	public decimal? SecondFadaRatingChange { get; set; }

	public decimal? FirstPoints
	{
		get
		{
			return Outcome switch
			{
				MatchOutcomeEnum.FirstWin => 1m,
				MatchOutcomeEnum.Draw => 0.5m,
				MatchOutcomeEnum.SecondWin => 0m,
				MatchOutcomeEnum.BothLose => 0m,
				_ => null
			};
		}
	}

	public decimal? SecondPoints
	{
		get
		{
			return Outcome switch
			{
				MatchOutcomeEnum.FirstWin => 0m,
				MatchOutcomeEnum.Draw => 0.5m,
				MatchOutcomeEnum.SecondWin => 1m,
				MatchOutcomeEnum.BothLose => 0m,
				_ => null
			};
		}
	}
}
