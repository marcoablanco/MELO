namespace Melo.Logic.Tests;

using Melo.Logic.Models;
using Melo.Logic.Services.Database;
using Melo.Logic.Services.Database.Models;
using Melo.Logic.Services.Database.Repositories;
using Melo.Logic.Services.Ratings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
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
	public async Task NationalKFactorUsesTimeAfterSixtyIncrements(int minutes, int seconds, int? expected)
	{
		await using var fixture = await Fixture.CreateAsync(1500, 1500, null);
		Assert.Equal(expected, fixture.Service.GetNationalKFactor(TimeSpan.FromMinutes(minutes), TimeSpan.FromSeconds(seconds)));
	}

	[Theory]
	[InlineData(10, 30, 5)]
	[InlineData(20, 30, 10)]
	[InlineData(59, 30, 15)]
	public async Task NationalKFactorUsesLowerRangeForPartialMinutes(int minutes, int seconds, int expected)
	{
		await using var fixture = await Fixture.CreateAsync(1500, 1500, null);
		var duration = TimeSpan.FromMinutes(minutes) + TimeSpan.FromSeconds(seconds);
		Assert.Equal(expected, fixture.Service.GetNationalKFactor(duration, TimeSpan.Zero));
	}

	[Fact]
	public async Task NationalKFactorRejectsNegativeTime()
	{
		await using var fixture = await Fixture.CreateAsync(1500, 1500, null);
		Assert.Throws<ArgumentOutOfRangeException>(() => fixture.Service.GetNationalKFactor(TimeSpan.FromSeconds(-1), TimeSpan.Zero));
		Assert.Throws<ArgumentOutOfRangeException>(() => fixture.Service.GetNationalKFactor(TimeSpan.Zero, TimeSpan.FromSeconds(-1)));
	}

	[Fact]
	public async Task SummaryDistinguishesZeroFromMissingNationalChanges()
	{
		await using var fixture = await Fixture.CreateAsync(1500, 1500, 15);
		await using (var context = new ContextDb(fixture.Options))
		{
			var games = await context.TournamentGames.ToListAsync();
			games[0].NationalRatingChange = 0m;
			games[1].NationalRatingChange = null;
			await context.SaveChangesAsync();
		}

		var summary = Assert.Single(await fixture.Repository.SearchAsync("", true));
		Assert.Equal(0m, summary.EloNational!.Value.Value);

		await using (var context = new ContextDb(fixture.Options))
		{
			var game = await context.TournamentGames.SingleAsync(item => item.Round == 1);
			game.NationalRatingChange = null;
			await context.SaveChangesAsync();
		}
		summary = Assert.Single(await fixture.Repository.SearchAsync("", true));
		Assert.Null(summary.EloNational!.Value.Value);
	}

	[Theory]
	[InlineData(1500, 1500, 30, 15)]
	[InlineData(1500, 1600, 10, 6.40064999802885)]
	[InlineData(2000, 1500, 30, 2.72727272727273)]
	[InlineData(1500, 2000, 30, 27.2727272727273)]
	public async Task CalculatesNationalWinVariationWithoutPersisting(int rating, int opponentRating, int kFactor, double expected)
	{
		await using var fixture = await Fixture.CreateAsync(rating, opponentRating, kFactor);
		var player = await fixture.Repository.GetAsync(1);

		var variation = await fixture.Service.GetVariationAsync(player.Games[0]);

		Assert.Equal(expected, (double)variation!.Value, 10);
		Assert.Equal(variation, player.Games[0].NationalRatingChange);
		Assert.Null(player.NationalRatingChange);
		await using var context = new ContextDb(fixture.Options);
		var stored = await context.PlayerTournaments.Include(item => item.Games).SingleAsync();
		Assert.Equal(3m, stored.Games.Single(game => game.Round == 1).NationalRatingChange);
		Assert.Equal(2m, stored.Games.Single(game => game.Round == 2).NationalRatingChange);
		Assert.Equal(42m, stored.FideRatingChange);
		Assert.Equal(7m, stored.Games.Single(game => game.Round == 1).FideRatingChange);
	}

	[Fact]
	public async Task CalculatesListWithDrawLossAndMissingData()
	{
		await using var fixture = await Fixture.CreateAsync(1500, 1500, 15);
		await using (var context = new ContextDb(fixture.Options))
		{
			var player = await context.PlayerTournaments.Include(item => item.Games).SingleAsync();
			player.Games[0].Result = GameResultDb.Draw;
			player.Games[1].Result = GameResultDb.Loss;
			player.Games.Add(new TournamentGameDb { Round = 3, Opponent = "C", Result = null, OpponentNationalRating = 1500, NationalRatingChange = 4m });
			await context.SaveChangesAsync();
		}
		var model = await fixture.Repository.GetAsync(1);

		var variations = await fixture.Service.GetVariationAsync(model.Games.ToList());

		Assert.Equal(new decimal?[] { 0m, -7.5m, null }, variations);
		Assert.Null(model.NationalRatingChange);
		await using var verification = new ContextDb(fixture.Options);
		var stored = await verification.PlayerTournaments.Include(item => item.Games).SingleAsync();
		Assert.Equal(4m, stored.Games.Single(game => game.Round == 3).NationalRatingChange);
	}

	[Theory]
	[InlineData(true, false, false)]
	[InlineData(false, true, false)]
	[InlineData(false, false, true)]
	public async Task MissingNationalInputsClearVariationEvenWhenFideIsAvailable(bool missingK, bool missingPlayer, bool missingOpponent)
	{
		await using var fixture = await Fixture.CreateAsync(missingPlayer ? null : 1500, missingOpponent ? null : 1500, missingK ? null : 15);
		var model = await fixture.Repository.GetAsync(1);
		Assert.Null(await fixture.Service.GetVariationAsync(model.Games[0]));
		Assert.Null(model.NationalRatingChange);
		await using var context = new ContextDb(fixture.Options);
		var stored = await context.PlayerTournaments.Include(item => item.Games).SingleAsync();
		Assert.Equal(3m, stored.Games.Single(game => game.Round == 1).NationalRatingChange);
	}

	[Fact]
	public async Task AllMissingVariationsAreSetToNullWithoutPersisting()
	{
		await using var fixture = await Fixture.CreateAsync(1500, 1500, null);
		var model = await fixture.Repository.GetAsync(1);
		await fixture.Service.GetVariationAsync(model.Games.ToList());
		Assert.Null(model.NationalRatingChange);
		await using var context = new ContextDb(fixture.Options);
		Assert.All(model.Games, game => Assert.Null(game.NationalRatingChange));
		Assert.Equal(new decimal?[] { 3m, 2m }, (await context.TournamentGames.OrderBy(game => game.Round).ToListAsync()).Select(game => game.NationalRatingChange));
	}

	[Fact]
	public async Task SupportsMultipleParentsAndPreservesUnselectedGames()
	{
		await using var fixture = await Fixture.CreateAsync(1500, 1500, 15);
		await using (var context = new ContextDb(fixture.Options))
		{
			var tournament = await context.Tournaments.SingleAsync();
			context.PlayerTournaments.Add(new PlayerTournamentDb
			{
				Tournament = tournament, ChrPlayerNumber = "2", PlayerName = "Sam", ChrUrl = "url",
				NationalRating = 1500, Games = new List<TournamentGameDb>
				{
					new TournamentGameDb { Round = 1, Opponent = "D", Result = GameResultDb.Loss, OpponentNationalRating = 1500 }
				}
			});
			await context.SaveChangesAsync();
		}
		var first = await fixture.Repository.GetAsync(1);
		var second = await fixture.Repository.GetAsync(2);
		var variations = await fixture.Service.GetVariationAsync(new List<TournamentGameModel> { first.Games[0], second.Games[0] });
		Assert.Equal(new decimal?[] { 7.5m, -7.5m }, variations);
		Assert.Null(first.NationalRatingChange);
		Assert.Null(second.NationalRatingChange);
	}

	[Fact]
	public async Task CalculatesGamesEvenIfTheyAreNoLongerInTheDatabase()
	{
		await using var fixture = await Fixture.CreateAsync(1500, 1500, 15);
		var model = await fixture.Repository.GetAsync(1);
		await using (var context = new ContextDb(fixture.Options))
		{
			var game = await context.TournamentGames.SingleAsync(item => item.Round == 2);
			context.TournamentGames.Remove(game);
			await context.SaveChangesAsync();
		}
		await fixture.Service.GetVariationAsync(model.Games.ToList());
		Assert.Equal(7.5m, model.Games[0].NationalRatingChange);
		Assert.Equal(7.5m, model.Games[1].NationalRatingChange);
		Assert.Null(model.NationalRatingChange);
		await using var verification = new ContextDb(fixture.Options);
		var stored = await verification.PlayerTournaments.Include(item => item.Games).SingleAsync();
		Assert.Equal(3m, stored.Games.Single(game => game.Round == 1).NationalRatingChange);
	}

	[Fact]
	public async Task CalculatesUnsavedGamesWithoutDatabaseAccess()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var service = new RatingsService(services);
		var unsaved = new PlayerTournamentModel("Open", nationalRating: 1500) { NationalKFactor = 15 };
		var game = new TournamentGameModel(unsaved, 1, "A", GameResultModel.Win, opponentNationalRating: 1500);
		Assert.Equal(7.5m, await service.GetVariationAsync(game));
		Assert.Equal(7.5m, game.NationalRatingChange);
	}

	[Fact]
	public async Task RestoresEarlierVariationsWhenCalculationFails()
	{
		await using var fixture = await Fixture.CreateAsync(1500, 1500, 15);
		await using (var context = new ContextDb(fixture.Options))
		{
			var game = await context.TournamentGames.SingleAsync(item => item.Round == 2);
			game.OpponentNationalRating = -1;
			await context.SaveChangesAsync();
		}
		var model = await fixture.Repository.GetAsync(1);

		await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => fixture.Service.GetVariationAsync(model.Games.ToList()));

		Assert.Equal(3m, model.Games[0].NationalRatingChange);
		Assert.Equal(2m, model.Games[1].NationalRatingChange);
		Assert.Null(model.NationalRatingChange);
	}

	[Theory]
	[InlineData(-1, 1500, 15)]
	[InlineData(1500, -1, 15)]
	[InlineData(1500, 1500, 0)]
	public async Task RejectsInvalidInputs(int rating, int opponentRating, int kFactor)
	{
		await using var fixture = await Fixture.CreateAsync(rating, opponentRating, kFactor);
		var model = await fixture.Repository.GetAsync(1);
		await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => fixture.Service.GetVariationAsync(model.Games[0]));
	}

	[Theory]
	[InlineData(0, 1500)]
	[InlineData(1500, 0)]
	public async Task UnratedPlayerHasNoCalculatedVariation(int rating, int opponentRating)
	{
		await using var fixture = await Fixture.CreateAsync(rating, opponentRating, 15);
		var model = await fixture.Repository.GetAsync(1);

		Assert.Null(await fixture.Service.GetVariationAsync(model.Games[0]));
		Assert.Null(model.Games[0].NationalRatingChange);
	}

	private sealed class Fixture : IAsyncDisposable
	{
		private readonly SqliteConnection connection;
		private readonly ServiceProvider services;

		private Fixture(SqliteConnection connection, DbContextOptions<ContextDb> options, ServiceProvider services)
		{
			this.connection = connection;
			this.services = services;
			Options = options;
			Repository = services.GetRequiredService<IPlayerTournamentRepository>();
			Service = new RatingsService(services);
		}

		public DbContextOptions<ContextDb> Options { get; }
		public IPlayerTournamentRepository Repository { get; }
		public IRatingsService Service { get; }

		public static async Task<Fixture> CreateAsync(int? rating, int? opponentRating, int? kFactor)
		{
			var connection = new SqliteConnection("Data Source=:memory:");
			await connection.OpenAsync();
			var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
			await using (var context = new ContextDb(options))
			{
				await context.Database.EnsureCreatedAsync();
				context.PlayerTournaments.Add(new PlayerTournamentDb
				{
					Tournament = new TournamentDb { ChrTournamentId = "tnr1", TournamentName = "Open", NationalKFactor = kFactor },
					ChrPlayerNumber = "1", ChrUrl = "url", PlayerName = "Alex",
					NationalRating = rating, FideRating = 2300, FideRatingChange = 42m,
					Games = new List<TournamentGameDb>
					{
						new TournamentGameDb { Round = 1, Opponent = "A", Result = GameResultDb.Win, OpponentNationalRating = opponentRating, OpponentFideRating = 2200, NationalRatingChange = 3m, FideRatingChange = 7m },
						new TournamentGameDb { Round = 2, Opponent = "B", Result = GameResultDb.Win, OpponentNationalRating = 1500, NationalRatingChange = 2m }
					}
				});
				await context.SaveChangesAsync();
			}
			var factory = Substitute.For<IDbContextFactory<ContextDb>>();
			factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
			var services = new ServiceCollection().AddSingleton(factory).AddSingleton<IPlayerTournamentRepository, PlayerTournamentRepository>().BuildServiceProvider();
			return new Fixture(connection, options, services);
		}

		public async ValueTask DisposeAsync()
		{
			await services.DisposeAsync();
			await connection.DisposeAsync();
		}
	}
}
