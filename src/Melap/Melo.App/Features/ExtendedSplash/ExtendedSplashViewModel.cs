namespace Melo.App.Features.ExtendedSplash;

using Melo.App.Bases;
using Melo.Logic.Services.Database;
using Melo.Logic.Services.Profiles;
using Microsoft.Extensions.Logging;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.App.Features.ExtendedSplash.Strings;

public class ExtendedSplashViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IDatabaseService databaseService;
	private readonly ILogger<ExtendedSplashViewModel> logger;
	private readonly INavigationService navigationService;
	private readonly IProfileService profileService;
	private bool initializationStarted;

	public ExtendedSplashViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		databaseService = serviceProvider.GetRequiredService<IDatabaseService>();
		logger = serviceProvider.GetRequiredService<ILogger<ExtendedSplashViewModel>>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		profileService = serviceProvider.GetRequiredService<IProfileService>();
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
