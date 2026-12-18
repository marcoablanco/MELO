namespace Notelo.App.Services.Alerts;

using CommunityToolkit.Maui.Alerts;
using Notelo.App.Services.MainThread;

public class AlertService : IAlertService
{
	private readonly IMainThreadService mainThreadService;

	public AlertService(IServiceProvider serviceProvider)
	{
		mainThreadService = serviceProvider.GetRequiredService<IMainThreadService>();
	}

	public Task ShowAlertAsync(string title, string message, string dismissText)
	{
		return mainThreadService.InvokeAsync(() => Shell.Current.DisplayAlertAsync(title, message, dismissText));
	}

	public Task ShowToastAsync(string message)
	{
		return mainThreadService.InvokeAsync(() => Toast.Make(message).Show());
	}

	public Task<bool> ShowConfirmationAsync(string title, string message, string acceptText, string cancelText)
	{
		return mainThreadService.InvokeAsync(() => Shell.Current.DisplayAlertAsync(title, message, acceptText, cancelText));
	}

}
