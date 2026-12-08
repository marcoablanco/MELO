namespace Melo.Logic.Services.Database.Models.Builders;

using Melo.Logic.Models;

internal class TournamentGameModelBuilder
{
	private readonly TournamentGameDb game;

	public TournamentGameModelBuilder(TournamentGameDb game)
	{
		this.game = game;
	}

	public TournamentGameModel Build(PlayerTournamentModel playerTournament)
	{
		game.EnsureNotNull();
		return new TournamentGameModel(playerTournament, game.Round, game.Opponent, GameResultSerializer.ToModel(game.Result), game.OpponentFideRating, game.OpponentNationalRating, game.FideRatingChange)
		{
			NationalRatingChange = game.NationalRatingChange
		};
	}
}
