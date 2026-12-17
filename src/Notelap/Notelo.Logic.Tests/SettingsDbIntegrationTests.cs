namespace Notelo.Logic.Tests;

using Notelo.Logic.Services.Database;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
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

		var settingsService = new SettingsService(services);
		Assert.Null(await settingsService.GetAnalyticsConsentAsync());
		await settingsService.SetAnalyticsConsentAsync(initialConsent);

		var reloadedSettingsService = new SettingsService(services);
		Assert.Equal(initialConsent, await reloadedSettingsService.GetAnalyticsConsentAsync());
		await reloadedSettingsService.SetAnalyticsConsentAsync(!initialConsent);
		Assert.Equal(!initialConsent, await settingsService.GetAnalyticsConsentAsync());

		await using var verification = new ContextDb(options);
		var saved = Assert.Single(await verification.Settings.ToListAsync());
		Assert.Equal(1u, saved.Id);
	}

	[Fact]
	public async Task InitialDatabaseStartsWithoutConsent()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;

		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();

		await using var verification = new ContextDb(options);
		Assert.Empty(await verification.Settings.ToListAsync());
	}
}
