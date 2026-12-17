namespace Notelo.App.Features.Settings;

using Notelo.App.Bases;
using Notelo.App.Features.Settings.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Settings;
using ReactiveUI.SourceGenerators;

public partial class SettingsViewModel : BaseViewModel
{
	private readonly IAnalyticsService analyticsService;
	private readonly IAlertService alertService;
	private readonly ISettingsService settingsService;

	public SettingsViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		var navigationService = serviceProvider.GetRequiredService<INavigationService>();
		settingsService = serviceProvider.GetRequiredService<ISettingsService>();
		AnalyticsConsent = false;
		SaveCommand = CreateCommand(SaveAsync);
		ManageFederationsCommand = CreateCommand(navigationService.GoToSearchFederationAsync);
	}

	[Reactive]
	public partial bool AnalyticsConsent { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> SaveCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> ManageFederationsCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		try
		{
			AnalyticsConsent = await settingsService.GetAnalyticsConsentAsync() ?? false;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.LoadError, Text.Dismiss);
		}
	}

	private async Task SaveAsync()
	{
		try
		{
			await settingsService.SetAnalyticsConsentAsync(AnalyticsConsent);
			analyticsService.UserConsent = AnalyticsConsent;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.SaveError, Text.Dismiss);
		}
	}
}
