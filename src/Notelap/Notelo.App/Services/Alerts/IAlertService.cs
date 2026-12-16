namespace Notelo.App.Services.Alerts;

public interface IAlertService
{
	Task ShowAlertAsync(string title, string message, string dismissText);

	Task<bool> ShowConfirmationAsync(string title, string message, string acceptText, string cancelText);

	Task ShowToastAsync(string message);
}
