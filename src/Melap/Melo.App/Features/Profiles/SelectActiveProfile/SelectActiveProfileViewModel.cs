namespace Melo.App.Features.Profiles.SelectActiveProfile;

using Melo.App.Bases;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.Logic.Services.Profiles;
using Microsoft.Extensions.Logging;
using ReactiveUI.SourceGenerators;
using Melo.App.Features.Profiles.SelectActiveProfile.Strings;

public partial class SelectActiveProfileViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly ILogger<SelectActiveProfileViewModel> logger;
	private readonly INavigationService navigationService;
	private readonly IProfileService profileService;

	public SelectActiveProfileViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		logger = serviceProvider.GetRequiredService<ILogger<SelectActiveProfileViewModel>>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		profileService = serviceProvider.GetRequiredService<IProfileService>();

		SelectCommand = ReactiveCommand.CreateFromTask<ProfileToSelectModel>(SelectCommandExecuteAsync);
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
			logger.LogError(exception, "Could not load profiles.");
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.LoadFailed, Text.Dismiss);
		}
	}

	private async Task SelectCommandExecuteAsync(ProfileToSelectModel profile)
	{
		profile.EnsureNotNull();

		try
		{
			await profileService.SetActiveAsync(profile.Profile.Id);
			await navigationService.GoToDashboardAsync();
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Could not select the active profile.");
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.SelectFailed, Text.Dismiss);
		}
	}
}