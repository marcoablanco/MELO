namespace Melo.App.Bases;

using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Microsoft.Extensions.Logging;
using Melo.App.Bases.Strings;

public abstract class BasePrototypeViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly ILogger<BasePrototypeViewModel> logger;

	protected BasePrototypeViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		logger = serviceProvider.GetRequiredService<ILogger<BasePrototypeViewModel>>();
		Navigation = serviceProvider.GetRequiredService<INavigationService>();
	}

	protected INavigationService Navigation { get; }

	public async Task RunAsync(Func<Task> action)
	{
		try
		{
			await action();
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Prototype action failed.");
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.Error, Text.Dismiss);
		}
	}
}
