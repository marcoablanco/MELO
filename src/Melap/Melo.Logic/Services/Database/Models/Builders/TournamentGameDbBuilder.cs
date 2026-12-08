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
					   Result = GameResultSerializer.ToDatabase(game.Result),
					   OpponentFideRating = game.OpponentFideRating,
					   OpponentNationalRating = game.OpponentNationalRating,
					   FideRatingChange = game.FideRatingChange,
					   NationalRatingChange = game.NationalRatingChange
				   };
		}

		throw new InvalidOperationException("Data is required to build a tournament game.");
	}
}