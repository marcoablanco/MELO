namespace Melo.Logic.Services.Database.Models.Builders;

using Melo.Logic.Models;

public class PlayerTournamentDbBuilder
{
	private PlayerTournamentModel? playerTournamentModel;

	public PlayerTournamentDbBuilder(PlayerTournamentModel tournament)
	{
		playerTournamentModel = tournament;
	}

	public PlayerTournamentDb Build()
	{
		if (playerTournamentModel.IsNotNull())
		{
			playerTournamentModel.ChrTournamentId.EnsureNotNullOrEmpty();
			playerTournamentModel.ChrPlayerNumber.EnsureNotNullOrEmpty();
			playerTournamentModel.ChrUrl.EnsureNotNullOrEmpty();
			playerTournamentModel.UpdatedAt.EnsureNotNull();

			return new PlayerTournamentDb
				   {
					   Id = playerTournamentModel.DbPlayerTournamentId.GetValueOrDefault(),
					   ProfileId = playerTournamentModel.DbProfileId,
					   Tournament = new TournamentDb
					   {
						   ChrTournamentId = playerTournamentModel.ChrTournamentId,
						   TournamentName = playerTournamentModel.TournamentName,
						   GameDuration = playerTournamentModel.GameDuration,
						   GameIncrement = playerTournamentModel.GameIncrement
					   },
					   ChrPlayerNumber = playerTournamentModel.ChrPlayerNumber,
					   PlayerName = playerTournamentModel.PlayerName,
					   ChrUrl = playerTournamentModel.ChrUrl,
					   FideRating = playerTournamentModel.FideRating,
					   NationalRating = playerTournamentModel.NationalRating,
					   FideRatingChange = playerTournamentModel.FideRatingChange,
					   NationalRatingChange = playerTournamentModel.NationalRatingChange,
					   StartDate = playerTournamentModel.StartDate,
					   EndDate = playerTournamentModel.EndDate,
					   Location = playerTournamentModel.Location,
					   Games = playerTournamentModel.Games
													.Select(game => new TournamentGameDbBuilder(game).Build())
													.ToList(),
					   UpdatedAt = playerTournamentModel.UpdatedAt.Value
				   };
		}

		throw new InvalidOperationException("Data is required to build a player tournament.");
	}
}