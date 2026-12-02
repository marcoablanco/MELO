namespace Melo.Logic.AppConfiguration;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repositories;
using Services;
using System.Diagnostics.CodeAnalysis;

[ExcludeFromCodeCoverage]
public static class AppBootstrapper
{
	public static IServiceCollection InitAppLogic(this IServiceCollection services)
	{
		return services
			.RegisterDatabase()
			.RegisterServices();
	}

	private static IServiceCollection RegisterDatabase(this IServiceCollection services)
	{
		return services.AddDbContext<MeloDb>((sp, options) =>
		{
			var settings = sp.GetRequiredService<DatabaseSettings>();
			options.UseSqlite($"Data Source={settings.DbPath}");
		});
	}

	private static IServiceCollection RegisterServices(this IServiceCollection services)
	{
		return services.AddSingleton<IPlayerSearchService, PlayerSearchService>();
	}
}
