namespace Melo.App.Features.Settings;

using Melo.App.Bases;
using Melo.App.Features.Settings.Strings;
using Melo.App.Services.Alerts;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Services.Settings;
using ReactiveUI.SourceGenerators;

public partial class SettingsViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly ISettingsService settingsService;

	public SettingsViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		settingsService = serviceProvider.GetRequiredService<ISettingsService>();

		ConsentStatus = string.Empty;
		SetConsentCommand = CreateCommand<bool>(SetConsentAsync);
	}

	[Reactive]
	public partial string ConsentStatus { get; set; }

	public ReactiveCommand<bool, RxVoid> SetConsentCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		ConsentStatus = analyticsService.UserConsent ? Text.AnalyticsAllowed : Text.AnalyticsDeclined;
	}

	private async Task SetConsentAsync(bool consent)
	{
		try
		{
			await settingsService.SetAnalyticsConsentAsync(consent);
			analyticsService.UserConsent = consent;
			ConsentStatus = consent ? Text.AnalyticsAllowed : Text.AnalyticsDeclined;
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.SaveError, Text.Dismiss);
		}
	}
}
