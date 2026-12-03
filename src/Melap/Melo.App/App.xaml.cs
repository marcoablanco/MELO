namespace Melo.App;

using Features.Main;
using Controls;
using Melo.Logic.Services.Database;
using Microsoft.Extensions.Logging;
using System.Resources;

public partial class App : Application
{
	private static readonly ResourceManager StartupResources = new("Melo.App.Features.Main.MainResources", typeof(App).Assembly);
	private readonly IDatabaseService databaseService;
	private readonly ILogger<App> logger;
	private readonly AppShell shell;

	public App(IServiceProvider services)
	{
		shell = services.GetRequiredService<AppShell>();
		databaseService = services.GetRequiredService<IDatabaseService>();
		logger = services.GetRequiredService<ILogger<App>>();
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var message = new LabelControl
		{
			Text = StartupResources.GetString("InitializingDatabase")
				?? throw new InvalidOperationException("The database initialization resource is missing."),
			Margin = new Thickness(24),
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		var window = new Window(new ContentPage { Content = message });
		window.Created += async (_, _) =>
		{
			try
			{
				await databaseService.MigrateAsync();
			}
			catch (Exception exception)
			{
				logger.LogError(exception, "Database migration failed during startup.");
				message.Text = StartupResources.GetString("DatabaseInitializationFailed")
					?? throw new InvalidOperationException("The database initialization error resource is missing.");
				return;
			}

			window.Page = shell;
		};

		return window;
	}
}