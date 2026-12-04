namespace Melo.App.Services.Navigation;

using Features.Main;
using Features.Profiles;
using Features.Dashboard;
using Features.Profiles.SelectActiveProfile;

public sealed class NavigationService : INavigationService
{
	private readonly AppShell shell;

	public NavigationService(IServiceProvider services)
	{
		shell = services.GetRequiredService<AppShell>();
	}

	public Task GoToCreateProfileAsync()
	{
		return shell.GoToAsync($"//{nameof(ProfilePage)}");
	}

	public Task GoToDashboardAsync()
	{
		return shell.GoToAsync($"//{nameof(DashboardPage)}");
	}

	public Task GoToSelectActiveProfileAsync()
	{
		return shell.GoToAsync($"//{nameof(SelectActiveProfilePage)}");
	}
}
