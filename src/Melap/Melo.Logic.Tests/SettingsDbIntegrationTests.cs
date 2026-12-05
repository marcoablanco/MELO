namespace Melo.Logic.Tests;

using Melo.Logic.Services.Database;
using Melo.Logic.Services.Database.Models;
using Melo.Logic.Services.Database.Repositories;
using Melo.Logic.Services.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

public class SettingsDbIntegrationTests
{
	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task ConsentPersistsAndCanBeChanged(bool initialConsent)
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;

		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			.Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection()
			.AddSingleton(factory)
			.AddSingleton<ISettingsRepository>(s => new SettingsRepository(s))
			.BuildServiceProvider();

		var settings = new SettingsService(services);
		Assert.Null(await settings.GetAnalyticsConsentAsync());
		await settings.SetAnalyticsConsentAsync(initialConsent);

		var reloaded = new SettingsService(services);
		Assert.Equal(initialConsent, await reloaded.GetAnalyticsConsentAsync());
		await reloaded.SetAnalyticsConsentAsync(!initialConsent);
		Assert.Equal(!initialConsent, await settings.GetAnalyticsConsentAsync());

		await using var verification = new ContextDb(options);
		var saved = Assert.Single(await verification.Settings.ToListAsync());
		Assert.Equal(1u, saved.Id);
	}

	[Fact]
	public async Task MigrationPreservesExistingProfilesAndStartsWithoutConsent()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;

		await using (var context = new ContextDb(options))
		{
			await context.GetService<IMigrator>().MigrateAsync("20261204170115_AddProfileCreatedAt");
			context.Profiles.Add(new ProfileDb("Alex") { IsActive = true });
			await context.SaveChangesAsync();
			await context.Database.MigrateAsync();
		}

		await using var verification = new ContextDb(options);
		var profile = Assert.Single(await verification.Profiles.ToListAsync());
		Assert.Equal("Alex", profile.Name);
		Assert.True(profile.IsActive);
		Assert.Empty(await verification.Settings.ToListAsync());
	}
}
