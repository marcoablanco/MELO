namespace Melo.App.Features.Profiles.SelectActiveProfile;

using Melo.App.Bases;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Services.Profiles;
using ReactiveUI.SourceGenerators;
using Melo.App.Features.Profiles.SelectActiveProfile.Strings;

public partial class SelectActiveProfileViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;
	private readonly IProfileService profileService;

	public SelectActiveProfileViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		profileService = serviceProvider.GetRequiredService<IProfileService>();

		SelectCommand = CreateCommand<ProfileToSelectModel>(SelectCommandExecuteAsync);
		Profiles = new List<ProfileToSelectModel>();
	}

	[Reactive]
	public partial List<ProfileToSelectModel> Profiles { get; set; }

	public ReactiveCommand<ProfileToSelectModel, RxVoid> SelectCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();

		try
		{
			var result = await profileService.GetAllAsync();

			Profiles = result.Select(profile => ProfileToSelectModel.From(profile, SelectCommand))
							 .ToList();
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.LoadFailed, Text.Dismiss);
		}
	}

	private async Task SelectCommandExecuteAsync(ProfileToSelectModel profile)
	{
		profile.EnsureNotNull();

		try
		{
			await profileService.SetActiveAsync(profile.Profile.DbProfileId);
			await navigationService.GoToDashboardAsync();
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.SelectFailed, Text.Dismiss);
		}
	}
}