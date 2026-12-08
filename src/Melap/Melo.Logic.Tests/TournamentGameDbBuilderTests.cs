namespace Melo.Logic.Tests;

using Melo.Logic.Models;
using Melo.Logic.Services.Database.Models;
using Melo.Logic.Services.Database.Models.Builders;
using Xunit;

public class TournamentGameDbBuilderTests
{
	[Theory]
	[InlineData(1500, 1400)]
	[InlineData(null, null)]
	public void BuildsDatabaseRecordFromGame(int? fideRating, int? nationalRating)
	{
		var playerTournament = new PlayerTournamentModel("Open");
		var game = new TournamentGameModel(playerTournament, 3, "Opponent", GameResultModel.Win, fideRating, nationalRating);

		var record = new TournamentGameDbBuilder(game).Build();

		Assert.Equal(3, record.Round);
		Assert.Equal("Opponent", record.Opponent);
		Assert.Equal(GameResultDb.Win, record.Result);
		Assert.Equal(fideRating, record.OpponentFideRating);
		Assert.Equal(nationalRating, record.OpponentNationalRating);
	}

	[Theory]
	[InlineData(null)]
	[InlineData(0.0)]
	[InlineData(1.25)]
	public void PreservesFideRatingChange(double? fideRatingChange)
	{
		var playerTournament = new PlayerTournamentModel("Open");
		var change = (decimal?)fideRatingChange;
		var game = new TournamentGameModel(playerTournament, 1, "Opponent", GameResultModel.Win, fideRatingChange: change);

		var record = new TournamentGameDbBuilder(game).Build();
		var restored = new TournamentGameModelBuilder(record).Build(playerTournament);

		Assert.Equal(change, record.FideRatingChange);
		Assert.Equal(change, restored.FideRatingChange);
	}

	[Fact]
	public void RejectsMissingGame()
	{
		Assert.Throws<InvalidOperationException>(() => new TournamentGameDbBuilder(null!).Build());
	}

	[Fact]
	public void RejectsGameFromAnotherTournament()
	{
		var first = new PlayerTournamentModel("First");
		var second = new PlayerTournamentModel("Second");
		var game = new TournamentGameModel(first, 1, "Opponent", GameResultModel.Win);

		Assert.Throws<InvalidOperationException>(() => second.AddGame(game));
		Assert.Empty(second.Games);
	}

	[Theory]
	[InlineData(GameResultDb.Win)]
	[InlineData(GameResultDb.Draw)]
	[InlineData(GameResultDb.Loss)]
	[InlineData(null)]
	public void ConvertsGameResult(GameResultDb? expected)
	{
		var result = expected switch
		{
			GameResultDb.Win => GameResultModel.Win,
			GameResultDb.Draw => GameResultModel.Draw,
			GameResultDb.Loss => GameResultModel.Loss,
			null => null,
			_ => throw new InvalidOperationException()
		};
		var playerTournament = new PlayerTournamentModel("Open");
		var record = new TournamentGameDbBuilder(new TournamentGameModel(playerTournament, 1, "Opponent", result)).Build();
		Assert.Equal(expected, record.Result);

		var model = new TournamentGameModelBuilder(record).Build(playerTournament);
		Assert.Equal(result, model.Result);
		Assert.Same(playerTournament, model.PlayerTournament);
	}
}
