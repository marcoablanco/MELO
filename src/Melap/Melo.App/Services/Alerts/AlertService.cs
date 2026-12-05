namespace Melo.App.Services.Alerts;

using Melo.App.Features.Main;
using CommunityToolkit.Maui.Alerts;
using Melo.App.Services.MainThread;

public class AlertService : IAlertService
{
	private readonly IMainThreadService mainThreadService;
	private readonly AppShell shell;

	public AlertService(IServiceProvider services)
	{
		mainThreadService = services.GetRequiredService<IMainThreadService>();
		shell = services.GetRequiredService<AppShell>();
	}

	public Task ShowAlertAsync(string title, string message, string dismissText)
	{
		return mainThreadService.InvokeAsync(() => shell.DisplayAlertAsync(title, message, dismissText));
	}

	public Task ShowToastAsync(string message)
	{
		return mainThreadService.InvokeAsync(() => Toast.Make(message).Show());
	}
}
