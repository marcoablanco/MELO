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
	private readonly INavigationService navigation;
	private readonly ITournamentsService tournamentsService;
	private readonly IAlertService alerts;
	private readonly IAnalyticsService analytics;

	public DashboardViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		navigation = serviceProvider.GetRequiredService<INavigationService>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		alerts = serviceProvider.GetRequiredService<IAlertService>();
		analytics = serviceProvider.GetRequiredService<IAnalyticsService>();
		Tournaments = new List<ResumeTournamentUIModel>();
		CreateTournamentCommand = CreateCommand(navigation.GoToCreateTournamentAsync);
		SearchTournamentCommand = CreateCommand(navigation.GoToSearchTournamentAsync);
		SettingsCommand = CreateCommand(navigation.GoToSettingsAsync);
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
			analytics.SendError(exception);
			await alerts.ShowToastAsync(Text.LoadError);
		}
	}

	private async Task OpenTournamentAsync(uint id)
	{
		try
		{
			await navigation.GoToTournamentDetailAsync(id);
		}
		catch (Exception exception)
		{
			analytics.SendError(exception);
			await alerts.ShowToastAsync(Text.OpenError);
		}
	}

}
