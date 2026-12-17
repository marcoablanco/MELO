namespace Notelo.App.Features.Players.SearchPlayer;

using Notelo.App.Bases;
using Notelo.App.Features.Players.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Federations;
using Notelo.Logic.Services.Players;
using ReactiveUI.SourceGenerators;

public partial class SearchPlayerViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly IFederationsService federationsService;
	private readonly INavigationService navigationService;
	private readonly IPlayersService playersService;
	private List<FederationModel> federations;
	private List<PlayerModel> players;

	public SearchPlayerViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		federationsService = serviceProvider.GetRequiredService<IFederationsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
		federations = new List<FederationModel>();
		players = new List<PlayerModel>();
		FederationNames = new List<string>();
		PlayerNames = new List<string>();
		SearchText = string.Empty;
		IdentifierText = string.Empty;
		DuplicateWarning = string.Empty;
		SelectedFederationIndex = 0;
		SelectedPlayerIndex = -1;
		SearchCommand = CreateCommand(SearchAsync);
		OpenCommand = CreateCommand(OpenAsync);
		CreatePlayerCommand = CreateCommand(CreateAsync);
	}

	[Reactive]
	public partial string SearchText { get; set; }

	[Reactive]
	public partial string IdentifierText { get; set; }

	[Reactive]
	public partial List<string> FederationNames { get; private set; }

	[Reactive]
	public partial int SelectedFederationIndex { get; set; }

	[Reactive]
	public partial List<string> PlayerNames { get; private set; }

	[Reactive]
	public partial int SelectedPlayerIndex { get; set; }

	[Reactive]
	public partial string DuplicateWarning { get; private set; }

	[Reactive]
	public partial bool ForTournament { get; private set; }

	[Reactive]
	public partial bool CanCreatePlayer { get; private set; }

	public uint? ParticipationId { get; private set; }
	public uint? TournamentId { get; private set; }
	public ReactiveCommand<RxVoid, RxVoid> SearchCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> OpenCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CreatePlayerCommand { get; }

	public void SetData(bool isForTournament, uint? tournamentId, uint? participationId = null)
	{
		if (isForTournament && (!tournamentId.HasValue || tournamentId.Value == 0))
			throw new ArgumentOutOfRangeException(nameof(tournamentId));
		if (participationId.HasValue && (!isForTournament || participationId.Value == 0))
			throw new ArgumentOutOfRangeException(nameof(participationId));
		ForTournament = isForTournament;
		TournamentId = isForTournament ? tournamentId : null;
		ParticipationId = participationId;
		CanCreatePlayer = !participationId.HasValue;
	}

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		try
		{
			federations = await federationsService.GetAllAsync();
			FederationNames = new List<string> { Text.AnyFederation };
			FederationNames.AddRange(federations.Select(federation => federation.Name));
			if (PlayerNames.Count == 0)
				await SearchAsync();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.LoadError);
		}
	}

	private async Task SearchAsync()
	{
		try
		{
			if (!IdentifierText.IsNullOrWhiteSpace())
			{
				if (SelectedFederationIndex <= 0 || SelectedFederationIndex > federations.Count)
				{
					await alertService.ShowToastAsync(Text.FederationRequired);
					return;
				}

				players = await playersService.FindByIdentifierAsync(
					federations[SelectedFederationIndex - 1].Id,
					IdentifierText.Trim());
				DuplicateWarning = players.Count > 1 ? Text.DuplicateCandidates : string.Empty;
			}
			else
			{
				players = await playersService.SearchAsync(SearchText);
				DuplicateWarning = string.Empty;
			}

			PlayerNames = players.Select(player => player.Name).ToList();
			SelectedPlayerIndex = -1;
			if (players.Count == 0)
				await alertService.ShowToastAsync(Text.NoResults);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.LoadError);
		}
	}

	private async Task OpenAsync()
	{
		if (SelectedPlayerIndex < 0 || SelectedPlayerIndex >= players.Count)
		{
			await alertService.ShowToastAsync(Text.SelectPlayerFirst);
			return;
		}

		try
		{
			if (ForTournament)
				await navigationService.GoToEditParticipationAsync(TournamentId!.Value, ParticipationId,
					players[SelectedPlayerIndex].Id);
			else
				await navigationService.GoToPlayerDetailAsync(players[SelectedPlayerIndex].Id);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.OpenError);
		}
	}

	private async Task CreateAsync()
	{
		if (!CanCreatePlayer)
			return;
		try
		{
			await navigationService.GoToEditPlayerAsync(null, ForTournament, TournamentId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.OpenError);
		}
	}
}