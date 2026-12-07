namespace Melo.Logic.Tests;

using Melo.Logic.Models;
using Melo.Logic.Services.Database.Models.Builders;
using Xunit;

public class PlayerTournamentDbBuilderTests
{
	[Fact]
	public void BuildsDatabaseRecordFromPlayerTournament()
	{
		var updatedAt = new DateTimeOffset(2026, 5, 23, 12, 0, 0, TimeSpan.Zero);
		var model = new PlayerTournamentModel("Open",
			new List<TournamentGameModel>
			{
				new TournamentGameModel(1, "Opponent", "1", 1500, 1400),
				new TournamentGameModel(2, "Another opponent", "0")
			},
			"Player", 1700, 1600, new DateOnly(2026, 5, 23), new DateOnly(2026, 5, 24), dbPlayerTournamentId: 10, location: "Chiclana")
		{
			DbProfileId = 2,
			ChrTournamentId = "tnr123",
			ChrPlayerNumber = "42",
			ChrUrl = "https://chess-results.com/tnr123.aspx?art=9&snr=42",
			UpdatedAt = updatedAt
		};

		var record = new PlayerTournamentDbBuilder(model).Build();

		Assert.Equal(10u, record.Id);
		Assert.Equal(2u, record.ProfileId);
		Assert.Equal("tnr123", record.Tournament.ChrTournamentId);
		Assert.Equal("42", record.ChrPlayerNumber);
		Assert.Equal(model.ChrUrl, record.ChrUrl);
		Assert.Equal("Open", record.Tournament.TournamentName);
		Assert.Equal("Player", record.PlayerName);
		Assert.Equal(updatedAt, record.UpdatedAt);
		Assert.Equal(1700, record.FideRating);
		Assert.Equal(1600, record.NationalRating);
		Assert.Equal(model.StartDate, record.StartDate);
		Assert.Equal(model.EndDate, record.EndDate);
		Assert.Equal("Chiclana", record.Location);
		Assert.Equal(2, record.Games.Count);
		Assert.Equal(1, record.Games[0].Round);
		Assert.Equal(1500, record.Games[0].OpponentFideRating);
		Assert.Equal(2, record.Games[1].Round);
		Assert.Equal("Another opponent", record.Games[1].Opponent);
	}

	[Fact]
	public void RejectsMissingPlayerTournament()
	{
		Assert.Throws<InvalidOperationException>(() => new PlayerTournamentDbBuilder(null!).Build());
	}

	[Fact]
	public void RejectsMissingIdentifiers()
	{
		var model = new PlayerTournamentModel("Open", new List<TournamentGameModel>());
		Assert.Throws<ArgumentException>(() => new PlayerTournamentDbBuilder(model).Build());
	}
}
