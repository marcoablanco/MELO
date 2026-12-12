namespace Melo.App.Features.ExtendedSplash;

using Melo.App.Bases;
using Melo.Logic.Services.Database;
using Melo.App.Services.Alerts;
using Melo.App.Services.MainThread;
using Melo.App.Services.Navigation;
using Melo.App.Features.ExtendedSplash.Strings;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Services.Settings;

public class ExtendedSplashViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly IDatabaseService databaseService;
	private readonly IMainThreadService mainThreadService;
	private readonly INavigationService navigationService;
	private readonly ISettingsService settingsService;
	private bool initializationStarted;

	public ExtendedSplashViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		databaseService = serviceProvider.GetRequiredService<IDatabaseService>();
		mainThreadService = serviceProvider.GetRequiredService<IMainThreadService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		settingsService = serviceProvider.GetRequiredService<ISettingsService>();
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

			var consent = await settingsService.GetAnalyticsConsentAsync();
			if (consent is null)
			{
				consent = await alertService.ShowConfirmationAsync(Text.AnalyticsTitle, Text.AnalyticsConsent,
																   Text.AnalyticsAccept, Text.AnalyticsDecline);
				await settingsService.SetAnalyticsConsentAsync(consent.Value);
			}

			analyticsService.UserConsent = consent.Value;

			await mainThreadService.EnqueueAsync(navigationService.GoToDashboardAsync);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.InitializationFailed, Text.Dismiss);
		}
	}
}
