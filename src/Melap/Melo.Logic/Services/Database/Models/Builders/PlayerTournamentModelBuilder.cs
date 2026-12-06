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
		playerTournament.ChrTournamentId.EnsureNotNullOrEmpty();
		playerTournament.ChrPlayerNumber.EnsureNotNullOrEmpty();

		var games = playerTournament.Games
									.OrderBy(game => game.Round)
									.Select(game => new TournamentGameModelBuilder(game).Build())
									.ToList();

		return new PlayerTournamentModel(playerTournament.TournamentName, games, playerTournament.PlayerName, playerTournament.FideRating, playerTournament.NationalRating, playerTournament.StartDate, playerTournament.EndDate, playerTournament.Id, playerTournament.ProfileId, playerTournament.ChrTournamentId, playerTournament.ChrPlayerNumber, playerTournament.ChrUrl, playerTournament.UpdatedAt, playerTournament.Location);
	}
}
