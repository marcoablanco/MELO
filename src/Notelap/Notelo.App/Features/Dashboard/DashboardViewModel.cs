namespace Notelo.App.Features.Dashboard;

using Notelo.App.Bases;
using Notelo.App.Features.Dashboard.Strings;
using Notelo.App.Models;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class DashboardViewModel : BaseViewModel
{
	private readonly INavigationService navigationService;
	private readonly ITournamentsService tournamentsService;
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;

	public DashboardViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		Tournaments = new List<ResumeTournamentUIModel>();
		CreateTournamentCommand = CreateCommand(navigationService.GoToCreateTournamentAsync);
		SearchTournamentCommand = CreateCommand(navigationService.GoToSearchTournamentAsync);
		SettingsCommand = CreateCommand(navigationService.GoToSettingsAsync);
		OpenTournamentCommand = CreateCommand<uint>(OpenTournamentAsync);
	}

	[Reactive]
	public partial List<ResumeTournamentUIModel> Tournaments { get; private set; }


	public ReactiveCommand<RxVoid, RxVoid> CreateTournamentCommand { get; }
	public ReactiveCommand<uint, RxVoid> OpenTournamentCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SearchTournamentCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SettingsCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		await LoadTournamentsAsync();
	}

	private async Task LoadTournamentsAsync()
	{
		try
		{
			var tournaments = await tournamentsService.GetResumesAsync();
			Tournaments = tournaments.Select(tournament => ResumeTournamentUIModel.From(tournament, OpenTournamentCommand))
									 .ToList();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.LoadError);
		}
	}

	private async Task OpenTournamentAsync(uint id)
	{
		try
		{
			await navigationService.GoToTournamentDetailAsync(id);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.OpenError);
		}
	}

}
