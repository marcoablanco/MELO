namespace Melo.App.Services.Alerts;

public interface IAlertService
{
	Task ShowAlertAsync(string title, string message, string dismissText);

	Task ShowToastAsync(string message, CancellationToken cancellationToken = default);
}
