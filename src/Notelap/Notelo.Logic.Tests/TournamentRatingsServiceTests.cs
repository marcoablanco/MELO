namespace Notelo.Logic.Tests;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Ratings;
using Notelo.Logic.Services.Ratings.Fada;
using Notelo.Logic.Services.Ratings.Fide;
using Xunit;

public class TournamentRatingsServiceTests
{
	[Fact]
	public async Task RecalculatesBothPlayersAndHonorsIndependentOverrides()
	{
		var game = new GameModel
		{
			TournamentId = 1, RoundId = 1, FirstParticipationId = 1, SecondParticipationId = 2,
			Outcome = MatchOutcomeEnum.FirstWin, WasPlayed = true
		};
		using var services = new ServiceCollection()
			.AddSingleton<IFideRatingsService, FideRatingsService>()
			.AddSingleton<IFadaRatingsService, FadaRatingsService>()
			.BuildServiceProvider();
		var service = new TournamentRatingsService(services);
		var tournament = new TournamentModel
		{
			Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1), IsFide = true,
			NationalFederationId = FederationModel.FadaId, NationalKFactor = 30,
			GameDuration = TimeSpan.FromMinutes(90), GameIncrement = TimeSpan.Zero
		};
		var first = new ParticipationModel { Id = 1, PlayerName = "First", FideRating = 1500, FadaRating = 1400 };
		var second = new ParticipationModel { Id = 2, PlayerName = "Second", FideRating = 1500, FadaRating = 1400, FideKFactor = 10, FadaKFactor = 10 };
		var participants = new List<ParticipationModel> { first, second };
		var snapshot = new TournamentRatingSnapshotModel
		{
			Tournament = tournament, Participants = participants,
			Games = new List<TournamentRatingGameModel> { new() { RoundNumber = 1, Game = game } }
		};

		await service.CalculateAsync(snapshot);
		Assert.Equal(10m, first.FideRatingChange);
		Assert.Equal(-5m, second.FideRatingChange);
		Assert.Equal(15m, first.FadaRatingChange);
		Assert.Equal(-5m, second.FadaRatingChange);

		game.CountsForFide = false;
		game.CountsForFada = false;
		await service.CalculateAsync(snapshot);
		Assert.Null(first.FideRatingChange);
		Assert.Null(second.FadaRatingChange);

		game.CountsForFide = true;
		game.CountsForFada = true;
		game.WasPlayed = null;
		second.FideRating = 1600;
		await service.CalculateAsync(snapshot);
		Assert.Equal(12.8m, first.FideRatingChange);
		Assert.Equal(-6.4m, second.FideRatingChange);
		Assert.True(first.FadaRatingChange > 15m);
		Assert.True(second.FadaRatingChange < -5m);

		game.CountsForFide = null;
		game.CountsForFada = null;
		await service.CalculateAsync(snapshot);
		Assert.Null(first.FideRatingChange);
		Assert.Null(first.FadaRatingChange);

		game.CountsForFide = true;
		game.CountsForFada = true;
		second.FideRating = 0;
		second.FadaRating = 0;
		await service.CalculateAsync(snapshot);
		Assert.Null(first.FideRatingChange);
		Assert.Null(second.FadaRatingChange);

		game.Outcome = null;
		second.FideRating = 1500;
		second.FadaRating = 1400;
		await service.CalculateAsync(snapshot);
		Assert.Null(first.FideRatingChange);
		Assert.Null(first.FadaRatingChange);

		game.Outcome = MatchOutcomeEnum.FirstWin;
		tournament.NationalFederationId = FederationModel.FegaxaId;
		await service.CalculateAsync(snapshot);
		Assert.NotNull(first.FideRatingChange);
		Assert.Null(first.FadaRatingChange);
	}

	[Theory]
	[InlineData(3, 5)]
	[InlineData(11, 10)]
	[InlineData(21, 15)]
	[InlineData(60, 30)]
	public async Task MissingFadaKUsesTimeControl(int minutes, int expectedK)
	{
		using var services = new ServiceCollection()
			.AddSingleton<IFideRatingsService, FideRatingsService>()
			.AddSingleton<IFadaRatingsService, FadaRatingsService>()
			.BuildServiceProvider();
		var service = new TournamentRatingsService(services);
		var first = new ParticipationModel { Id = 1, FadaRating = 1500 };
		var second = new ParticipationModel { Id = 2, FadaRating = 1500 };
		var snapshot = new TournamentRatingSnapshotModel
		{
			Tournament = new TournamentModel
			{
				NationalFederationId = FederationModel.FadaId,
				GameDuration = TimeSpan.FromMinutes(minutes), GameIncrement = TimeSpan.Zero
			},
			Participants = new List<ParticipationModel> { first, second },
			Games = new List<TournamentRatingGameModel>
			{
				new() { RoundNumber = 1, Game = new GameModel
				{
					FirstParticipationId = 1, SecondParticipationId = 2,
					Outcome = MatchOutcomeEnum.FirstWin, WasPlayed = true
				} }
			}
		};

		await service.CalculateAsync(snapshot);

		Assert.Equal(expectedK / 2m, first.FadaRatingChange);
		Assert.Equal(-expectedK / 2m, second.FadaRatingChange);
		Assert.Null(snapshot.Tournament.NationalKFactor);
		Assert.Null(first.FadaKFactor);
	}

	[Fact]
	public async Task ExplicitFadaKOverridesTimeControlAndMissingTimeDoesNotInventK()
	{
		using var services = new ServiceCollection()
			.AddSingleton<IFideRatingsService, FideRatingsService>()
			.AddSingleton<IFadaRatingsService, FadaRatingsService>()
			.BuildServiceProvider();
		var service = new TournamentRatingsService(services);
		var first = new ParticipationModel { Id = 1, FadaRating = 1500, FadaKFactor = 0 };
		var second = new ParticipationModel { Id = 2, FadaRating = 1500 };
		var game = new GameModel
		{
			FirstParticipationId = 1, SecondParticipationId = 2,
			Outcome = MatchOutcomeEnum.FirstWin, WasPlayed = true, CountsForFada = true
		};
		var snapshot = new TournamentRatingSnapshotModel
		{
			Tournament = new TournamentModel
			{
				NationalFederationId = FederationModel.FadaId, NationalKFactor = 10,
				GameDuration = TimeSpan.FromMinutes(90), GameIncrement = TimeSpan.Zero
			},
			Participants = new List<ParticipationModel> { first, second },
			Games = new List<TournamentRatingGameModel> { new() { RoundNumber = 1, Game = game } }
		};

		await service.CalculateAsync(snapshot);
		Assert.Equal(0m, first.FadaRatingChange);
		Assert.Equal(-5m, second.FadaRatingChange);

		snapshot.Tournament.NationalKFactor = null;
		snapshot.Tournament.GameIncrement = null;
		await service.CalculateAsync(snapshot);
		Assert.Equal(0m, first.FadaRatingChange);
		Assert.Null(second.FadaRatingChange);
	}

	[Theory]
	[InlineData(60, 1700, 1700, true)]
	[InlineData(60, 1800, 1700, false)]
	[InlineData(90, 1800, 1700, true)]
	[InlineData(90, 2400, 1700, false)]
	[InlineData(120, 2400, 1700, true)]
	public async Task AutomaticFideEligibilityUsesBothRatings(int minutes, int firstRating, int secondRating, bool expected)
	{
		var game = new GameModel
			{ FirstParticipationId = 1, SecondParticipationId = 2, Outcome = MatchOutcomeEnum.Draw, WasPlayed = true };
		using var services = new ServiceCollection()
			.AddSingleton<IFideRatingsService, FideRatingsService>()
			.AddSingleton<IFadaRatingsService, FadaRatingsService>()
			.BuildServiceProvider();
		var service = new TournamentRatingsService(services);
		var tournament = new TournamentModel
		{
			Id = 1, Name = "Open", StartDate = new DateOnly(2025, 1, 1), IsFide = true,
			GameDuration = TimeSpan.FromMinutes(minutes), GameIncrement = TimeSpan.Zero
		};
		var players = new List<ParticipationModel>
		{
			new() { Id = 1, FideRating = firstRating },
			new() { Id = 2, FideRating = secondRating }
		};
		await service.CalculateAsync(new TournamentRatingSnapshotModel
		{
			Tournament = tournament, Participants = players,
			Games = new List<TournamentRatingGameModel> { new() { RoundNumber = 1, Game = game } }
		});
		Assert.Equal(expected, players[0].FideRatingChange.HasValue);
		Assert.Equal(expected, players[1].FideRatingChange.HasValue);
	}

}
