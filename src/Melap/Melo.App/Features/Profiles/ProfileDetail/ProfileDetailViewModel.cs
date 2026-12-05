namespace Melo.App.Features.Profiles.ProfileDetail;

using Melo.App.Bases;
using Melo.App.Features.Profiles.ProfileDetail.Strings;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.Logic.Models;
using Melo.Logic.Services.Profiles;
using Microsoft.Extensions.Logging;
using ReactiveUI.SourceGenerators;

public partial class ProfileDetailViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly ILogger<ProfileDetailViewModel> logger;
	private readonly INavigationService navigationService;
	private readonly IProfileService profileService;

	public ProfileDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		logger = serviceProvider.GetRequiredService<ILogger<ProfileDetailViewModel>>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		profileService = serviceProvider.GetRequiredService<IProfileService>();

		Name = string.Empty;
		ProfileId = null;
		Profile = null;
		CanExecuteSaveCommand = false;
		SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync, this.WhenAnyValue(vm => vm.CanExecuteSaveCommand));
	}

	[Reactive]
	public partial string? Name { get; set; }

	[Reactive]
	public partial bool CanExecuteSaveCommand { get; set; }

	[Reactive]
	private partial uint? ProfileId { get; set; }

	[Reactive]
	private partial ProfileModel? Profile { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> SaveCommand { get; }

	public override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.WhenAnyValue(vm => vm.ProfileId, vm => vm.IsAppearing)
							.Where(state => state.Item1 is not null && state.Item2)
							.Select(state => state.Item1.GetValueOrDefault())
							.Subscribe(async id => await LoadProfileAsync(id)));
	}

	public void SetData(uint? profileId)
	{
		if (ProfileId != profileId)
		{
			CanExecuteSaveCommand = false;
			Profile = null;
			Name = string.Empty;
			ProfileId = profileId;
		}

		if (profileId is null)
			CanExecuteSaveCommand = true;
	}

	private async Task LoadProfileAsync(uint profileId)
	{
		if (Profile?.Id == profileId)
			return;

		try
		{
			var profile = await profileService.GetProfileAsync(profileId);

			Name = profile.Name;
			Profile = profile;
			CanExecuteSaveCommand = true;
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Could not load profile {ProfileId}.", profileId);

			if (!IsAppearing)
				return;

			await alertService.ShowAlertAsync(Text.Title, Text.Error, Text.Dismiss);

			if (IsAppearing)
				await navigationService.GoBackAsync();
		}
	}

	private async Task SaveAsync()
	{
		var name = Name;
		if (string.IsNullOrWhiteSpace(name))
		{
			await alertService.ShowToastAsync(Text.NameRequired);
			return;
		}

		try
		{
			if (ProfileId is not null)
			{
				await profileService.RenameAsync(ProfileId.Value, name.Trim());
			}
			else
			{
				var profile = await profileService.CreateAsync(name.Trim());
				Profile = profile;
				ProfileId = profile.Id;
			}

			await navigationService.GoBackAsync();
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Could not save profile.");
			await alertService.ShowAlertAsync(Text.Title, Text.Error, Text.Dismiss);
		}
	}
}