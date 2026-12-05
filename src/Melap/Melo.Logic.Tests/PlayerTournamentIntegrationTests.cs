namespace Melo.Logic.Tests;

using Melo.Logic.AppConfiguration;
using Melo.Logic.Services.Database;
using Melo.Logic.Services.Database.Models;
using Melo.Logic.Services.Database.Repositories;
using Melo.Logic.Services.Tournaments;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

public class PlayerTournamentIntegrationTests
{
	[Fact]
	public async Task RecentPlayerTournamentsAreLimitedOrderedAndScopedToProfile()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		uint firstProfile;
		uint secondProfile;

		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			var first = new ProfileDb("Alex");
			var second = new ProfileDb("Sam");
			context.Profiles.AddRange(first, second);
			await context.SaveChangesAsync();
			firstProfile = first.Id;
			secondProfile = second.Id;
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			.Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection()
			.AddSingleton(factory)
			.AddSingleton<IPlayerTournamentRepository>(s => new PlayerTournamentRepository(s))
			.BuildServiceProvider();
		var service = new PlayerTournamentService(services);
		var updatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
		var tournamentId = await service.CreateTournamentAsync("Open", "https://example.com/tournament", updatedAt);
		var ids = new List<uint>();

		for (var i = 0; i < 6; i++)
		{
			var item = await service.CreatePlayerTournamentAsync(firstProfile, tournamentId, "Alex",
															  $"https://example.com/player/{i}", updatedAt.AddDays(i));
			ids.Add(item.Id);
		}

		await service.CreatePlayerTournamentAsync(secondProfile, tournamentId, "Sam",
											   "https://example.com/player/sam", updatedAt.AddDays(10));

		var reloaded = new PlayerTournamentService(services);
		var recent = await reloaded.GetRecentAsync(firstProfile, 5);
		Assert.Equal(ids.Skip(1).Reverse(), recent.Select(item => item.Id));
		Assert.All(recent, item => Assert.Equal("Open", item.TournamentName));
		Assert.Single(await reloaded.GetRecentAsync(secondProfile, 5));

		var playerTournament = await reloaded.GetAsync(ids[0]);
		Assert.Equal(firstProfile, playerTournament.ProfileId);
		Assert.Equal(tournamentId, playerTournament.TournamentId);
		Assert.Equal("Alex", playerTournament.PlayerName);
		Assert.Equal("https://example.com/player/0", playerTournament.Url);
		Assert.Equal(updatedAt, playerTournament.UpdatedAt);
	}

	[Fact]
	public async Task MigrationPreservesProfilesAndSettings()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;

		await using (var context = new ContextDb(options))
		{
			await context.GetService<IMigrator>().MigrateAsync("20261205070131_AddSettings");
			context.Profiles.Add(new ProfileDb("Alex") { IsActive = true });
			context.Settings.Add(new SettingsDb { Id = 1, AnalyticsConsent = true });
			await context.SaveChangesAsync();
			await context.Database.MigrateAsync();
		}

		await using var verification = new ContextDb(options);
		Assert.Equal("Alex", Assert.Single(await verification.Profiles.ToListAsync()).Name);
		var settings = Assert.Single(await verification.Settings.ToListAsync());
		Assert.Equal(1u, settings.Id);
		Assert.True(settings.AnalyticsConsent);
		Assert.Empty(await verification.PlayerTournaments.ToListAsync());
	}

	[Fact]
	public void InitAppLogicRegistersPlayerTournamentService()
	{
		using var services = new ServiceCollection().AddLogging().InitAppLogic("tournaments-test.db")
													.BuildServiceProvider();
		Assert.NotNull(services.GetRequiredService<IPlayerTournamentService>());
	}
}
