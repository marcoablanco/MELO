namespace Notelo.App.Features.Tournaments.SearchTournament;

using Notelo.App.Bases;
using Notelo.App.Services.Navigation;
using Notelo.App.Services.Alerts;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class SearchTournamentViewModel : BaseViewModel
{
	private readonly INavigationService navigationService;
	private readonly ITournamentsService tournamentsService;
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private List<TournamentModel> tournaments;

	public SearchTournamentViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		tournaments = new List<TournamentModel>();
		SearchText = string.Empty;
		Results = new List<string>();
		SelectedIndex = -1;
		SearchCommand = CreateCommand(SearchAsync);
		OpenCommand = CreateCommand(OpenAsync);
	}

	[Reactive]
	public partial string SearchText { get; set; }

	[Reactive]
	public partial List<string> Results { get; private set; }

	[Reactive]
	public partial int SelectedIndex { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> SearchCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> OpenCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		await SearchAsync();
	}

	private async Task SearchAsync()
	{
		try
		{
			var results = await tournamentsService.SearchAsync(SearchText);
			SelectedIndex = -1;
			tournaments = results;
			Results = results.Select(tournament =>
				$"{tournament.Name} — {tournament.StartDate.ToString("d", System.Globalization.CultureInfo.CurrentUICulture)} (#{tournament.Id})")
				.ToList();
		}
		catch (Exception exception)
		{
			SelectedIndex = -1;
			tournaments = new List<TournamentModel>();
			Results = new List<string>();
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Strings.Text.TournamentLoadError);
		}
	}

	private async Task OpenAsync()
	{
		if (SelectedIndex < 0 || SelectedIndex >= tournaments.Count)
		{
			await alertService.ShowToastAsync(Strings.Text.SelectTournament);
			return;
		}

		await navigationService.GoToTournamentDetailAsync(tournaments[SelectedIndex].Id);
	}
}
