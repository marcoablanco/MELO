namespace Melo.App.Features.Tournaments;

using Melo.App.Bases;
using Melo.App.Bases.Strings;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.Logic.Services.Analytics;

public class TournamentSearchViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;

	public TournamentSearchViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();

		OpenTournamentCommand = CreateCommand(() => ExecuteAsync(navigationService.GoToTournamentDetailAsync));
		OpenPlayerCommand = CreateCommand(() => ExecuteAsync(() => navigationService.GoToPlayerTournamentDetailAsync()));
	}

	public ReactiveCommand<RxVoid, RxVoid> OpenTournamentCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> OpenPlayerCommand { get; }

	private async Task ExecuteAsync(Func<Task> action)
	{
		try
		{
			await action();
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.Error, Text.Dismiss);
		}
	}
}
