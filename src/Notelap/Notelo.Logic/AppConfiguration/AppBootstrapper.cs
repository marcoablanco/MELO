namespace Notelo.Logic.AppConfiguration;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Analytics.Insights;
using Notelo.Logic.Services.Database;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Downloads;
using Notelo.Logic.Services.Federations;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Ratings;
using Notelo.Logic.Services.Settings;
using Notelo.Logic.Services.Tournaments;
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
			.AddSingleton<IPlayersRepository>(s => new PlayersRepository(s))
			.AddSingleton<IPlayersService>(s => new PlayersService(s))
			.AddSingleton<IFederationsRepository>(s => new FederationsRepository(s))
			.AddSingleton<IFederationsService>(s => new FederationsService(s))
			.AddSingleton<ITournamentsRepository>(s => new TournamentsRepository(s))
			.AddSingleton<ITournamentsService>(s => new TournamentsService(s))
			.AddSingleton<ITournamentParticipationsRepository>(s => new TournamentParticipationsRepository(s))
			.AddSingleton<ITournamentParticipationsService>(s => new TournamentParticipationsService(s))
			.AddSingleton<IRatingsService>(s => new RatingsService(s))
			.AddSingleton(s => new HttpClient())
			.AddSingleton<IChessResultsService>(s => new ChessResultsService(s));
	}
}
