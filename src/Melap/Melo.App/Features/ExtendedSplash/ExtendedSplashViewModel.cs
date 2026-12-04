namespace Melo.App.Features.ExtendedSplash;

using Bases;
using Melo.Logic.Services.Database;
using Melo.Logic.Services.Profiles;
using Microsoft.Extensions.Logging;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Strings;

public sealed class ExtendedSplashViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IDatabaseService databaseService;
	private readonly ILogger<ExtendedSplashViewModel> logger;
	private readonly INavigationService navigationService;
	private readonly IProfileService profileService;
	private bool initializationStarted;

	public ExtendedSplashViewModel(IServiceProvider services) : base(services)
	{
		alertService = services.GetRequiredService<IAlertService>();
		databaseService = services.GetRequiredService<IDatabaseService>();
		logger = services.GetRequiredService<ILogger<ExtendedSplashViewModel>>();
		navigationService = services.GetRequiredService<INavigationService>();
		profileService = services.GetRequiredService<IProfileService>();
	}

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		if (initializationStarted)
			return;

		initializationStarted = true;
		try
		{
			await databaseService.MigrateAsync();
			if (await profileService.GetActiveAsync() is not null)
				await navigationService.GoToDashboardAsync();
			else if ((await profileService.GetAllAsync()).Count > 0)
				await navigationService.GoToSelectActiveProfileAsync();
			else
				await navigationService.GoToCreateProfileAsync();
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Application initialization failed.");
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.InitializationFailed, Text.Dismiss);
		}
	}
}
