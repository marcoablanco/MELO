namespace Melo.Logic.AppConfiguration;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Services.Analytics.Insights;
using Melo.Logic.Services.Database;
using Melo.Logic.Services.Database.Repositories;
using Melo.Logic.Services.Downloads;
using Melo.Logic.Services.Ratings;
using Melo.Logic.Services.Settings;
using System.Diagnostics.CodeAnalysis;

[ExcludeFromCodeCoverage]
public static class AppBootstrapper
{
	public static IServiceCollection InitAppLogic(this IServiceCollection services, string dbPath, string insightsConnectionString)
	{
		return services
			.RegisterDatabase(dbPath)
			.RegisterServices(insightsConnectionString);
	}

	private static IServiceCollection RegisterDatabase(this IServiceCollection services, string dbPath)
	{
		var connectionString = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource = dbPath }.ToString();
		return services.AddDbContextFactory<ContextDb>(options => options.UseSqlite(connectionString));
	}

	private static IServiceCollection RegisterServices(this IServiceCollection services, string insightsConnectionString)
	{
		return services
			.AddSingleton<IInsightsService>(s => new InsightsService(s, insightsConnectionString))
			.AddSingleton<IAnalyticsService>(s => new AnalyticsService(s))
			.AddSingleton<IDatabaseService>(s => new DatabaseService(s))
			.AddSingleton<ISettingsRepository>(s => new SettingsRepository(s))
			.AddSingleton<ISettingsService>(s => new SettingsService(s))
			.AddSingleton<IRatingsService>(s => new RatingsService(s))
			.AddSingleton(s => new HttpClient())
			.AddSingleton<IChessResultsService>(s => new ChessResultsService(s));
	}
}
