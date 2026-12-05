namespace Melo.Logic.Tests;

using Melo.Logic.Models;
using Melo.Logic.Services.Database.Models.Builders;
using Xunit;

public class TournamentGameDbBuilderTests
{
	[Theory]
	[InlineData(1500, 1400)]
	[InlineData(null, null)]
	public void BuildsDatabaseRecordFromGame(int? fideRating, int? nationalRating)
	{
		var game = new TournamentGameModel(3, "Opponent", "1", fideRating, nationalRating);

		var record = new TournamentGameDbBuilder(game).Build();

		Assert.Equal(3, record.Round);
		Assert.Equal("Opponent", record.Opponent);
		Assert.Equal("1", record.Result);
		Assert.Equal(fideRating, record.OpponentFideRating);
		Assert.Equal(nationalRating, record.OpponentNationalRating);
	}

	[Fact]
	public void RejectsMissingGame()
	{
		Assert.Throws<InvalidOperationException>(() => new TournamentGameDbBuilder(null!).Build());
	}
}
