namespace Melo.Logic.Services.Database.Models.Builders;

using Melo.Logic.Models;

public class TournamentGameDbBuilder
{
	private TournamentGameModel? game;

	public TournamentGameDbBuilder(TournamentGameModel game)
	{
		this.game = game;
	}

	public TournamentGameDb Build()
	{
		if (game.IsNotNull())
		{
			return new TournamentGameDb
				   {
					   Round = game.Round,
					   Opponent = game.Opponent,
					   Result = game.Result,
					   OpponentFideRating = game.OpponentFideRating,
					   OpponentNationalRating = game.OpponentNationalRating
				   };
		}

		throw new InvalidOperationException("Data is required to build a tournament game.");
	}
}