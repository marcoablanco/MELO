namespace Notelo.Logic.Tests;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Ratings.Fide;
using Xunit;

public class FideRatingsServiceTests
{
	[Fact]
	public async Task UsesEachOfficialProbabilityRangeInBothDirections()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var ratingsService = new FideRatingsService(services);
		int[] bounds =
		[
			3, 10, 17, 25, 32, 39, 46, 53, 61, 68, 76, 83, 91, 98, 106, 113, 121,
			129, 137, 145, 153, 162, 170, 179, 188, 197, 206, 215, 225, 235,
			245, 256, 267, 278, 290, 302, 315, 328, 344, 357, 374, 391, 411,
			432, 456, 484, 517, 559, 619, 735
		];
		var date = new DateOnly(2025, 10, 1);
		for (var index = 0; index <= bounds.Length; index++)
		{
			var start = index == 0 ? 0 : bounds[index - 1] + 1;
			var end = index == bounds.Length ? 800 : bounds[index];
			var probability = index == bounds.Length ? 1m : 0.5m + index * 0.01m;
			foreach (var difference in new[] { start, end })
			{
				var higher = new PlayerTournamentModel("Open", fideRating: 3000, startDate: date);
				var lower = new PlayerTournamentModel("Open", fideRating: 2650, startDate: date);
				var highGame = new TournamentGameModel(higher, 1, "Opponent", GameResultModel.Win,
					opponentFideRating: 3000 - difference);
				Assert.Equal(20m * (1m - probability), await ratingsService.GetVariationAsync(highGame));
				var lowGame = new TournamentGameModel(lower, 1, "Opponent", GameResultModel.Win,
					opponentFideRating: 2650 + difference);
				Assert.Equal(20m * probability, await ratingsService.GetVariationAsync(lowGame));
			}
		}
	}

	[Theory]
	[InlineData(2025, 9, 30, 2650, 2000, 16)]
	[InlineData(2025, 10, 1, 2650, 2000, 2)]
	[InlineData(2025, 10, 1, 2649, 1999, 16)]
	public async Task AppliesDateAndPlayerRatingForDifferenceCap(int year, int month, int day, int rating,
		int opponentRating, int expectedTenths)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var ratingsService = new FideRatingsService(services);
		var player = new PlayerTournamentModel("Open", fideRating: rating, startDate: new DateOnly(year, month, day));
		var game = new TournamentGameModel(player, 1, "Opponent", GameResultModel.Win, opponentFideRating: opponentRating);
		Assert.Equal(expectedTenths / 10m, await ratingsService.GetVariationAsync(game));
	}

	[Fact]
	public async Task UsesConfiguredFactorAndStoresUnroundedResults()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var ratingsService = new FideRatingsService(services);
		var player = new PlayerTournamentModel("Open", fideRating: 1600) { FideKFactor = 10 };
		var win = new TournamentGameModel(player, 1, "A", GameResultModel.Win, opponentFideRating: 1500);
		var draw = new TournamentGameModel(player, 2, "B", GameResultModel.Draw, opponentFideRating: 1600);
		var loss = new TournamentGameModel(player, 3, "C", GameResultModel.Loss, opponentFideRating: 1500);
		var pending = new TournamentGameModel(player, 4, "D", null, opponentFideRating: 1500, fideRatingChange: 9);
		var result = await ratingsService.GetVariationAsync(new List<TournamentGameModel> { win, draw, loss, pending });
		Assert.Equal(new decimal?[] { 3.6m, 0m, -6.4m, null }, result);
		Assert.Equal(3.6m, win.FideRatingChange);
		Assert.Null(pending.FideRatingChange);
	}

	[Fact]
	public async Task MissingInputsAreNotCalculatedAndInvalidInputsAreRejected()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var ratingsService = new FideRatingsService(services);
		var player = new PlayerTournamentModel("Open", fideRating: 1500);
		Assert.Equal(20, player.FideKFactor);
		Assert.Null(await ratingsService.GetVariationAsync(new TournamentGameModel(player, 1, "A", GameResultModel.Win)));
		Assert.Null(await ratingsService.GetVariationAsync(new TournamentGameModel(player, 1, "A", GameResultModel.Win, opponentFideRating: 0)));
		var missingDate = new TournamentGameModel(player, 1, "A", GameResultModel.Win, opponentFideRating: 2100);
		await Assert.ThrowsAsync<InvalidOperationException>(() => ratingsService.GetVariationAsync(missingDate));
		var oldPlayer = new PlayerTournamentModel("Open", fideRating: 1500, startDate: new DateOnly(2024, 2, 29));
		await Assert.ThrowsAsync<NotSupportedException>(() => ratingsService.GetVariationAsync(
			new TournamentGameModel(oldPlayer, 1, "A", GameResultModel.Win, opponentFideRating: 1500)));
		player.FideKFactor = -1;
		var validGame = new TournamentGameModel(player, 1, "A", GameResultModel.Win, opponentFideRating: 1500);
		var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => ratingsService.GetVariationAsync(validGame));
		Assert.Equal("The FIDE K factor must be non-negative.", exception.Message);
		player.FideKFactor = 0;
		Assert.Equal(0m, await ratingsService.GetVariationAsync(validGame));
	}

	[Fact]
	public async Task FailedBatchDoesNotChangeEarlierResults()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var ratingsService = new FideRatingsService(services);
		var player = new PlayerTournamentModel("Open", fideRating: 1500);
		var first = new TournamentGameModel(player, 1, "A", GameResultModel.Win, opponentFideRating: 1500, fideRatingChange: 3);
		var second = new TournamentGameModel(player, 2, "B", GameResultModel.Win, opponentFideRating: -1, fideRatingChange: 2);
		await Assert.ThrowsAsync<InvalidOperationException>(() => ratingsService.GetVariationAsync(
			new List<TournamentGameModel> { first, second }));
		Assert.Equal(3m, first.FideRatingChange);
		Assert.Equal(2m, second.FideRatingChange);
	}
}
