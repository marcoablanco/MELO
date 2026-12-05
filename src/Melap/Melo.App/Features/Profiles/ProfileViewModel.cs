namespace Melo.App.Features.Profiles;

using Melo.App.Bases;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.Logic.Services.Profiles;
using Microsoft.Extensions.Logging;
using Melo.App.Features.Profiles.Strings;

public class ProfileViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly ILogger<ProfileViewModel> logger;
	private readonly INavigationService navigationService;
	private readonly IProfileService profileService;
	private bool awaitingFirstProfile;

	public ProfileViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		logger = serviceProvider.GetRequiredService<ILogger<ProfileViewModel>>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		profileService = serviceProvider.GetRequiredService<IProfileService>();

		CreateCommand = ReactiveCommand.CreateFromTask(CreateAsync);
		SelectCommand = ReactiveCommand.CreateFromTask(SelectAsync);
		EditCommand = ReactiveCommand.CreateFromTask(EditAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> CreateCommand { get; }

	public ReactiveCommand<RxVoid, RxVoid> SelectCommand { get; }

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();

		if (!awaitingFirstProfile)
			return;

		await ExecuteAsync(async () =>
		{
			var profiles = await profileService.GetAllAsync();
			if (profiles.Count != 1)
			{
				awaitingFirstProfile = false;
				return;
			}

			var activeProfile = await profileService.GetActiveAsync();
			if (activeProfile is null)
				await profileService.SetActiveAsync(profiles[0].Id);
			else if (activeProfile.Id != profiles[0].Id)
			{
				awaitingFirstProfile = false;
				return;
			}

			await navigationService.GoToDashboardAsync();
			awaitingFirstProfile = false;
		});
	}

	private Task CreateAsync()
	{
		return ExecuteAsync(async () =>
		{
			awaitingFirstProfile = (await profileService.GetAllAsync()).Count == 0;
			await navigationService.GoToProfileDetailAsync();
		});
	}

	private Task SelectAsync()
	{
		return ExecuteAsync(async () =>
		{
			if ((await profileService.GetAllAsync()).Count == 0)
				await alertService.ShowToastAsync(Text.NoProfiles);
			else
				await navigationService.GoToSelectActiveProfileAsync();
		});
	}

	private Task EditAsync()
	{
		return ExecuteAsync(async () =>
		{
			var profile = await profileService.GetActiveAsync();
			if (profile is null)
				await alertService.ShowToastAsync(Text.NoActiveProfile);
			else
				await navigationService.GoToProfileDetailAsync(profile.Id);
		});
	}

	private async Task ExecuteAsync(Func<Task> action)
	{
		try
		{
			await action();
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Could not manage profiles.");
			await alertService.ShowAlertAsync(Text.Title, Text.Error, Text.Dismiss);
		}
	}
}
