namespace Melo.Logic.Tests;

using Melo.Logic.Models;
using Melo.Logic.Services.Database.Models;
using Melo.Logic.Services.Database.Models.Builders;
using Xunit;

public class PlayerTournamentModelTests
{
	[Fact]
	public void FromCopiesTournamentAndGamesInRoundOrder()
	{
		var updatedAt = new DateTimeOffset(2026, 5, 24, 12, 0, 0, TimeSpan.Zero);
		var record = new PlayerTournamentDb
		{
			Id = 10,
			ProfileId = 2,
			Tournament = new TournamentDb { ChrTournamentId = "tnr123", TournamentName = "Open" },
			ChrPlayerNumber = "42",
			ChrUrl = "https://chess-results.com/tnr123.aspx?art=9&snr=42",
			PlayerName = "Player",
			FideRating = 1700,
			NationalRating = 1600,
			StartDate = new DateOnly(2026, 5, 23),
			EndDate = new DateOnly(2026, 5, 24),
			Location = "Chiclana",
			UpdatedAt = updatedAt,
			Games = new List<TournamentGameDb>
			{
				new TournamentGameDb { Round = 10, Opponent = "Second", Result = GameResultDb.Loss },
				new TournamentGameDb { Round = 2, Opponent = "First", Result = GameResultDb.Win, OpponentFideRating = 1500, OpponentNationalRating = 1400 }
			}
		};

		var model = new PlayerTournamentModelBuilder(record).Build();

		Assert.Equal(10u, model.DbPlayerTournamentId);
		Assert.Equal(2u, model.DbProfileId);
		Assert.Equal(record.Tournament.ChrTournamentId, model.ChrTournamentId);
		Assert.Equal(record.ChrPlayerNumber, model.ChrPlayerNumber);
		Assert.Equal(record.ChrUrl, model.ChrUrl);
		Assert.Equal(record.Tournament.TournamentName, model.TournamentName);
		Assert.Equal(record.PlayerName, model.PlayerName);
		Assert.Equal(record.FideRating, model.FideRating);
		Assert.Equal(record.NationalRating, model.NationalRating);
		Assert.Equal(record.StartDate, model.StartDate);
		Assert.Equal(record.EndDate, model.EndDate);
		Assert.Equal("Chiclana", model.Location);
		Assert.Equal(updatedAt, model.UpdatedAt);
		Assert.Equal(new[] { 2, 10 }, model.Games.Select(game => game.Round));
		Assert.Equal("First", model.Games[0].Opponent);
		Assert.Equal(GameResultModel.Win, model.Games[0].Result);
		Assert.Equal(1500, model.Games[0].OpponentFideRating);
		Assert.Equal(1400, model.Games[0].OpponentNationalRating);
		Assert.Null(model.Games[1].OpponentFideRating);
		Assert.Null(model.Games[1].OpponentNationalRating);
	}

	[Fact]
	public void FromRejectsMissingChessResultsIdentifiers()
	{
		Assert.Throws<ArgumentException>(() => new PlayerTournamentModelBuilder(new PlayerTournamentDb()).Build());
	}
}
