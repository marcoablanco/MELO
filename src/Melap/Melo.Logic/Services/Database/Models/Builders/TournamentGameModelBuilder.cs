namespace Melo.Logic.Services.Database.Models.Builders;

using Melo.Logic.Models;

internal class TournamentGameModelBuilder
{
	private readonly TournamentGameDb game;

	public TournamentGameModelBuilder(TournamentGameDb game)
	{
		this.game = game;
	}

	public TournamentGameModel Build()
	{
		game.EnsureNotNull();
		return new TournamentGameModel(game.Round, game.Opponent, game.Result, game.OpponentFideRating, game.OpponentNationalRating);
	}
}
