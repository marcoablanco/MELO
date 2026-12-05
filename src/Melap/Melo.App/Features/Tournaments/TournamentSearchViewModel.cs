namespace Melo.App.Features.Tournaments;

using Melo.App.Bases;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.App.Features.Tournaments.Strings;
using Melo.Logic.Models;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class TournamentSearchViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly ITournamentService tournamentService;
	private readonly INavigationService navigationService;

	public TournamentSearchViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		tournamentService = serviceProvider.GetRequiredService<ITournamentService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		LastName = string.Empty;
		FirstName = string.Empty;
		Results = new List<CachedPlayerTournamentModel>();
		SearchCommand = CreateCommand(SearchAsync);
		OpenCommand = CreateCommand<CachedPlayerTournamentModel>(OpenAsync);
	}

	[Reactive]
	public partial string LastName { get; set; }

	[Reactive]
	public partial string FirstName { get; set; }

	[Reactive]
	public partial bool IncludeUnassociated { get; set; }

	[Reactive]
	public partial List<CachedPlayerTournamentModel> Results { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> SearchCommand { get; }
	public ReactiveCommand<CachedPlayerTournamentModel, RxVoid> OpenCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		await LoadAsync();
	}

	private async Task SearchAsync()
	{
		if (string.IsNullOrWhiteSpace(LastName) && string.IsNullOrWhiteSpace(FirstName))
		{
			await alertService.ShowAlertAsync(Text.Title, Text.NameRequired, Text.Dismiss);
			return;
		}

		await LoadAsync();
	}

	private async Task LoadAsync()
	{
		try
		{
			Results = await tournamentService.SearchAsync(LastName ?? string.Empty, FirstName ?? string.Empty,
																IncludeUnassociated);
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.Title, Text.LoadFailed, Text.Dismiss);
		}
	}

	private async Task OpenAsync(CachedPlayerTournamentModel playerTournament)
	{
		try
		{
			await navigationService.GoToCachedPlayerTournamentDetailAsync(playerTournament.Id);
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.Title, Text.LoadFailed, Text.Dismiss);
		}
	}
}
