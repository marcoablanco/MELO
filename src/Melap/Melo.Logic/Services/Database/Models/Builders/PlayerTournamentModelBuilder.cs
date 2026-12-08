namespace Melo.Logic.Services.Database.Models.Builders;

using Melo.Logic.Models;

internal class PlayerTournamentModelBuilder
{
	private readonly PlayerTournamentDb playerTournament;

	public PlayerTournamentModelBuilder(PlayerTournamentDb playerTournament)
	{
		this.playerTournament = playerTournament;
	}

	public PlayerTournamentModel Build()
	{
		playerTournament.EnsureNotNull();
		playerTournament.Tournament.ChrTournamentId.EnsureNotNullOrEmpty();
		playerTournament.ChrPlayerNumber.EnsureNotNullOrEmpty();

		var model = new PlayerTournamentModel(playerTournament.Tournament.TournamentName, playerTournament.PlayerName, playerTournament.FideRating, playerTournament.NationalRating, playerTournament.StartDate, playerTournament.EndDate, playerTournament.Id, playerTournament.ProfileId, playerTournament.Tournament.ChrTournamentId, playerTournament.ChrPlayerNumber, playerTournament.ChrUrl, playerTournament.UpdatedAt, playerTournament.Location)
		{
			FideRatingChange = playerTournament.FideRatingChange,
			NationalKFactor = playerTournament.Tournament.NationalKFactor,
			GameDuration = playerTournament.Tournament.GameDuration,
			GameIncrement = playerTournament.Tournament.GameIncrement
		};
		foreach (var game in playerTournament.Games.OrderBy(game => game.Round))
			model.AddGame(new TournamentGameModelBuilder(game).Build(model));
		return model;
	}
}
