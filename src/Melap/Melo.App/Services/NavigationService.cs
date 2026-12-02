namespace Melo.App.Services;

using Features.Main;

public sealed class NavigationService : INavigationService
{
	private readonly AppShell shell;

	public NavigationService(AppShell shell)
	{
		this.shell = shell;
	}

	public Task GoToAsync(string route)
	{
		return shell.GoToAsync(route);
	}
}
