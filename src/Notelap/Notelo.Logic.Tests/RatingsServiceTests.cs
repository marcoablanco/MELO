namespace Notelo.Logic.Tests;

using Notelo.Logic.Models;
using Notelo.Logic.Services.Ratings;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public class RatingsServiceTests
{
	[Theory]
	[InlineData(2, 0, null)]
	[InlineData(3, 0, 5)]
	[InlineData(10, 0, 5)]
	[InlineData(10, 1, 10)]
	[InlineData(11, 0, 10)]
	[InlineData(20, 0, 10)]
	[InlineData(20, 1, 15)]
	[InlineData(21, 0, 15)]
	[InlineData(59, 0, 15)]
	[InlineData(59, 1, 30)]
	[InlineData(60, 0, 30)]
	[InlineData(0, 3, 5)]
	public void NationalKFactorUsesTimeAfterSixtyIncrements(int minutes, int seconds, int? expected)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new RatingsService(services);

		Assert.Equal(expected, service.GetNationalKFactor(TimeSpan.FromMinutes(minutes), TimeSpan.FromSeconds(seconds)));
	}

	[Theory]
	[InlineData(10, 30, 5)]
	[InlineData(20, 30, 10)]
	[InlineData(59, 30, 15)]
	public void NationalKFactorUsesLowerRangeForPartialMinutes(int minutes, int seconds, int expected)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new RatingsService(services);
		var duration = TimeSpan.FromMinutes(minutes) + TimeSpan.FromSeconds(seconds);

		Assert.Equal(expected, service.GetNationalKFactor(duration, TimeSpan.Zero));
	}

	[Fact]
	public void NationalKFactorRejectsNegativeTime()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new RatingsService(services);

		Assert.Throws<ArgumentOutOfRangeException>(() => service.GetNationalKFactor(TimeSpan.FromSeconds(-1), TimeSpan.Zero));
		Assert.Throws<ArgumentOutOfRangeException>(() => service.GetNationalKFactor(TimeSpan.Zero, TimeSpan.FromSeconds(-1)));
	}

	[Theory]
	[InlineData(1500, 1500, 30, 15)]
	[InlineData(1500, 1600, 10, 6.40064999802885)]
	[InlineData(2000, 1500, 30, 2.72727272727273)]
	[InlineData(1500, 2000, 30, 27.2727272727273)]
	public async Task CalculatesNationalWinVariation(int rating, int opponentRating, int kFactor, double expected)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new RatingsService(services);
		var player = new PlayerTournamentModel("Open", nationalRating: rating) { NationalKFactor = kFactor };
		var game = new TournamentGameModel(player, 1, "Opponent", GameResultModel.Win, opponentNationalRating: opponentRating);

		var variation = await service.GetVariationAsync(game);

		Assert.Equal(expected, (double)variation!.Value, 10);
		Assert.Equal(variation, game.NationalRatingChange);
	}

	[Fact]
	public async Task CalculatesDrawLossAndMissingResults()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new RatingsService(services);
		var player = new PlayerTournamentModel("Open", nationalRating: 1500) { NationalKFactor = 15 };
		var games = new List<TournamentGameModel>
		{
			new TournamentGameModel(player, 1, "A", GameResultModel.Draw, opponentNationalRating: 1500),
			new TournamentGameModel(player, 2, "B", GameResultModel.Loss, opponentNationalRating: 1500),
			new TournamentGameModel(player, 3, "C", null, opponentNationalRating: 1500) { NationalRatingChange = 4m }
		};

		var variations = await service.GetVariationAsync(games);

		Assert.Equal(new decimal?[] { 0m, -7.5m, null }, variations);
		Assert.Null(games[2].NationalRatingChange);
	}

	[Theory]
	[InlineData(null, 1500, 15)]
	[InlineData(1500, null, 15)]
	[InlineData(1500, 1500, null)]
	[InlineData(0, 1500, 15)]
	[InlineData(1500, 0, 15)]
	public async Task MissingOrUnratedInputsHaveNoVariation(int? rating, int? opponentRating, int? kFactor)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new RatingsService(services);
		var player = new PlayerTournamentModel("Open", nationalRating: rating) { NationalKFactor = kFactor };
		var game = new TournamentGameModel(player, 1, "Opponent", GameResultModel.Win, opponentNationalRating: opponentRating);

		Assert.Null(await service.GetVariationAsync(game));
	}

	[Theory]
	[InlineData(-1, 1500, 15)]
	[InlineData(1500, -1, 15)]
	[InlineData(1500, 1500, 0)]
	public async Task RejectsInvalidInputs(int rating, int opponentRating, int kFactor)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new RatingsService(services);
		var player = new PlayerTournamentModel("Open", nationalRating: rating) { NationalKFactor = kFactor };
		var game = new TournamentGameModel(player, 1, "Opponent", GameResultModel.Win, opponentNationalRating: opponentRating);

		await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetVariationAsync(game));
	}

	[Fact]
	public async Task DoesNotChangeEarlierGamesWhenCalculationFails()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new RatingsService(services);
		var player = new PlayerTournamentModel("Open", nationalRating: 1500) { NationalKFactor = 15 };
		var games = new List<TournamentGameModel>
		{
			new TournamentGameModel(player, 1, "A", GameResultModel.Win, opponentNationalRating: 1500) { NationalRatingChange = 3m },
			new TournamentGameModel(player, 2, "B", GameResultModel.Win, opponentNationalRating: -1) { NationalRatingChange = 2m }
		};

		await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetVariationAsync(games));
		Assert.Equal(3m, games[0].NationalRatingChange);
		Assert.Equal(2m, games[1].NationalRatingChange);
	}
}
