namespace Notelo.Logic.Tests;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Ratings;
using Notelo.Logic.Services.Ratings.Fada;
using Notelo.Logic.Services.Ratings.Fide;
using Xunit;

public class TournamentRatingsServiceTests
{
	[Fact]
	public async Task RecalculatesBothPlayersAndHonorsIndependentOverrides()
	{
		var roundsRepository = new TestRoundsRepository();
		var gamesRepository = new TestGamesRepository();
		var game = new GameModel
		{
			TournamentId = 1, RoundId = 1, FirstParticipationId = 1, SecondParticipationId = 2,
			Outcome = MatchOutcomeEnum.FirstWin, WasPlayed = true
		};
		gamesRepository.Games.Add(game);
		using var services = new ServiceCollection()
			.AddSingleton<IRoundsRepository>(roundsRepository)
			.AddSingleton<IGamesRepository>(gamesRepository)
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

		await service.CalculateAsync(tournament, participants);
		Assert.Equal(10m, first.FideRatingChange);
		Assert.Equal(-5m, second.FideRatingChange);
		Assert.Equal(15m, first.FadaRatingChange);
		Assert.Equal(-5m, second.FadaRatingChange);

		game.CountsForFide = false;
		game.CountsForFada = false;
		await service.CalculateAsync(tournament, participants);
		Assert.Null(first.FideRatingChange);
		Assert.Null(second.FadaRatingChange);

		game.CountsForFide = true;
		game.CountsForFada = true;
		game.WasPlayed = null;
		second.FideRating = 1600;
		await service.CalculateAsync(tournament, participants);
		Assert.Equal(12.8m, first.FideRatingChange);
		Assert.Equal(-6.4m, second.FideRatingChange);
		Assert.True(first.FadaRatingChange > 15m);
		Assert.True(second.FadaRatingChange < -5m);

		second.FideRating = 0;
		second.FadaRating = 0;
		await service.CalculateAsync(tournament, participants);
		Assert.Null(first.FideRatingChange);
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
		var roundsRepository = new TestRoundsRepository();
		var gamesRepository = new TestGamesRepository();
		gamesRepository.Games.Add(new GameModel
			{ FirstParticipationId = 1, SecondParticipationId = 2, Outcome = MatchOutcomeEnum.Draw, WasPlayed = true });
		using var services = new ServiceCollection()
			.AddSingleton<IRoundsRepository>(roundsRepository)
			.AddSingleton<IGamesRepository>(gamesRepository)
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
		await service.CalculateAsync(tournament, players);
		Assert.Equal(expected, players[0].FideRatingChange.HasValue);
		Assert.Equal(expected, players[1].FideRatingChange.HasValue);
	}

	private sealed class TestRoundsRepository : IRoundsRepository
	{
		public Task<List<RoundModel>> GetAllAsync(uint tournamentId)
		{
			return Task.FromResult(new List<RoundModel> { new() { Id = 1, TournamentId = tournamentId, Number = 1 } });
		}

		public Task<RoundModel?> GetAsync(uint tournamentId, uint roundId) { throw new NotSupportedException(); }
		public Task<uint> SaveAsync(RoundModel round) { throw new NotSupportedException(); }
		public Task DeleteAsync(uint tournamentId, uint roundId) { throw new NotSupportedException(); }
	}

	private sealed class TestGamesRepository : IGamesRepository
	{
		public List<GameModel> Games { get; } = new List<GameModel>();

		public Task<List<GameModel>> GetAllAsync(uint tournamentId, uint roundId) { return Task.FromResult(Games); }
		public Task<uint> SaveAsync(GameModel game) { throw new NotSupportedException(); }
		public Task DeleteAsync(uint tournamentId, uint roundId, uint gameId) { throw new NotSupportedException(); }
	}
}
