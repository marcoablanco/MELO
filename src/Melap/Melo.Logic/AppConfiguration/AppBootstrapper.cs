namespace Melo.Logic.AppConfiguration;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Melo.Logic.Services.Database;
using Melo.Logic.Services.Database.Repositories;
using Melo.Logic.Services.Profiles;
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
			.AddSingleton<IDatabaseService>(s => new DatabaseService(s))
			.AddSingleton<IProfileRepository>(s => new ProfileRepository(s))
			.AddSingleton<IProfileService>(s => new ProfileService(s));
	}
}
