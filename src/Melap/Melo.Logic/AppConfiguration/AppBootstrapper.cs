namespace Melo.Logic.AppConfiguration;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Services.Database;
using Services.Database.Repositories;
using Services.Profiles;
using System.Diagnostics.CodeAnalysis;

[ExcludeFromCodeCoverage]
public static class AppBootstrapper
{
	public static IServiceCollection InitAppLogic(this IServiceCollection services, string dbPath)
	{
		return services
			.RegisterDatabase(dbPath)
			.RegisterServices();
	}

	private static IServiceCollection RegisterDatabase(this IServiceCollection services, string dbPath)
	{
		var connectionString = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource = dbPath }.ToString();
		return services.AddDbContextFactory<ContextDb>(options => options.UseSqlite(connectionString));
	}

	private static IServiceCollection RegisterServices(this IServiceCollection services)
	{
		return services
			.AddSingleton<IDatabaseService, DatabaseService>()
			.AddSingleton<IProfileRepository, ProfileRepository>()
			.AddSingleton<IProfileService, ProfileService>();
	}
}
