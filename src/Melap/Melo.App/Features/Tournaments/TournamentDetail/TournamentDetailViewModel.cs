namespace Melo.App.Features.Tournaments.TournamentDetail;

using Melo.App.Bases;
using Melo.App.Bases.Strings;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Models;
using ReactiveUI.SourceGenerators;

public partial class TournamentDetailViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;

	public TournamentDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		Tournament = null;

		OpenPlayerCommand = CreateCommand(() => ExecuteAsync(() => navigationService.GoToPlayerTournamentDetailAsync()));
		AssociateCommand = CreateCommand(() => ExecuteAsync(navigationService.GoToSelectProfileForPlayerAsync));
	}

	public ReactiveCommand<RxVoid, RxVoid> OpenPlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> AssociateCommand { get; }

	[Reactive]
	public partial TournamentDetailsModel? Tournament { get; set; }

	public void SetData(TournamentDetailsModel tournament)
	{
		Tournament = tournament;
	}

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
