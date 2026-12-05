namespace Melo.App.Features.Dashboard;

using Melo.App.Bases;
using Melo.Logic.Services.Profiles;

public class DashboardViewModel : BasePrototypeViewModel
{
	private readonly IProfileService profileService;

	public DashboardViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		profileService = serviceProvider.GetRequiredService<IProfileService>();
	}

	public async Task<string> GetActiveNameAsync()
	{
		return (await profileService.GetActiveAsync())?.Name ?? string.Empty;
	}

	public Task OpenProfilesAsync() => Navigation.GoToProfilesAsync();
	public Task OpenSettingsAsync() => Navigation.GoToSettingsAsync();
	public Task OpenSearchAsync() => Navigation.GoToTournamentSearchAsync();
}
