namespace Notelo.Logic.Tests;

using Notelo.Logic.Models;
using Notelo.Logic.Services.Ratings.Fada;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public class FadaRatingsServiceTests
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
		var service = new FadaRatingsService(services);

		Assert.Equal(expected, service.GetNationalKFactor(TimeSpan.FromMinutes(minutes), TimeSpan.FromSeconds(seconds)));
	}

	[Theory]
	[InlineData(10, 30, 5)]
	[InlineData(20, 30, 10)]
	[InlineData(59, 30, 15)]
	public void NationalKFactorUsesLowerRangeForPartialMinutes(int minutes, int seconds, int expected)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new FadaRatingsService(services);
		var duration = TimeSpan.FromMinutes(minutes) + TimeSpan.FromSeconds(seconds);

		Assert.Equal(expected, service.GetNationalKFactor(duration, TimeSpan.Zero));
	}

	[Fact]
	public void NationalKFactorRejectsNegativeTime()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new FadaRatingsService(services);

		Assert.Throws<InvalidOperationException>(() => service.GetNationalKFactor(TimeSpan.FromSeconds(-1), TimeSpan.Zero));
		Assert.Throws<InvalidOperationException>(() => service.GetNationalKFactor(TimeSpan.Zero, TimeSpan.FromSeconds(-1)));
	}

	[Theory]
	[InlineData(1500, 1500, 30, 15)]
	[InlineData(1500, 1600, 10, 6.40064999802885)]
	[InlineData(2000, 1500, 30, 2.72727272727273)]
	[InlineData(1500, 2000, 30, 27.2727272727273)]
	public async Task CalculatesNationalWinVariation(int rating, int opponentRating, int kFactor, double expected)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new FadaRatingsService(services);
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
		var service = new FadaRatingsService(services);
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
	[InlineData(1600, 1400, 1600, 1500)]
	[InlineData(1400, 1700, 1500, 1700)]
	[InlineData(0, 0, 1500, 1500)]
	[InlineData(null, null, 1500, 1500)]
	public async Task UsesHigherFideRatingWhenBothRatingsExist(int? fideRating, int? opponentFideRating,
		int effectiveRating, int effectiveOpponentRating)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new FadaRatingsService(services);
		var player = new PlayerTournamentModel("Open", fideRating: fideRating, nationalRating: 1500) { NationalKFactor = 15 };
		var game = new TournamentGameModel(player, 1, "Opponent", GameResultModel.Win,
			opponentFideRating: opponentFideRating, opponentNationalRating: 1500);
		var effectivePlayer = new PlayerTournamentModel("Open", nationalRating: effectiveRating) { NationalKFactor = 15 };
		var effectiveGame = new TournamentGameModel(effectivePlayer, 1, "Opponent", GameResultModel.Win,
			opponentNationalRating: effectiveOpponentRating);

		Assert.Equal(await service.GetVariationAsync(effectiveGame), await service.GetVariationAsync(game));
	}

	[Theory]
	[InlineData(-1, 1500)]
	[InlineData(1500, -1)]
	public async Task RejectsNegativeFideRatings(int fideRating, int opponentFideRating)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new FadaRatingsService(services);
		var player = new PlayerTournamentModel("Open", fideRating: fideRating, nationalRating: 1500) { NationalKFactor = 15 };
		var game = new TournamentGameModel(player, 1, "Opponent", GameResultModel.Win,
			opponentFideRating: opponentFideRating, opponentNationalRating: 1500);

		await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetVariationAsync(game));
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
		var service = new FadaRatingsService(services);
		var player = new PlayerTournamentModel("Open", nationalRating: rating) { NationalKFactor = kFactor };
		var game = new TournamentGameModel(player, 1, "Opponent", GameResultModel.Win, opponentNationalRating: opponentRating);

		Assert.Null(await service.GetVariationAsync(game));
	}

	[Theory]
	[InlineData(-1, 1500, 15)]
	[InlineData(1500, -1, 15)]
	[InlineData(1500, 1500, -1)]
	public async Task RejectsInvalidInputs(int rating, int opponentRating, int kFactor)
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new FadaRatingsService(services);
		var player = new PlayerTournamentModel("Open", nationalRating: rating) { NationalKFactor = kFactor };
		var game = new TournamentGameModel(player, 1, "Opponent", GameResultModel.Win, opponentNationalRating: opponentRating);

		if (kFactor < 0)
			await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetVariationAsync(game));
		else
			await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetVariationAsync(game));
	}

	[Fact]
	public async Task ZeroKFactorProducesZeroVariation()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new FadaRatingsService(services);
		var player = new PlayerTournamentModel("Open", nationalRating: 1500) { NationalKFactor = 0 };
		var game = new TournamentGameModel(player, 1, "Opponent", GameResultModel.Win, opponentNationalRating: 1500);
		Assert.Equal(0m, await service.GetVariationAsync(game));
	}

	[Fact]
	public async Task DoesNotChangeEarlierGamesWhenCalculationFails()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new FadaRatingsService(services);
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
