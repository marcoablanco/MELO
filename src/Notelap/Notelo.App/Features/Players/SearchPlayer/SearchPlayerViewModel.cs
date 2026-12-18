namespace Notelo.App.Features.Players.SearchPlayer;

using Notelo.App.Bases;
using Notelo.App.Features.Players.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Federations;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class SearchPlayerViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly IFederationsService federationsService;
	private readonly INavigationService navigationService;
	private readonly IPlayersService playersService;
	private readonly ITournamentParticipationsService participationsService;
	private List<FederationModel> federations;
	private List<PlayerModel> players;
	private bool forPersonalGame;
	private Action<uint>? onSelected;

	public SearchPlayerViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		federationsService = serviceProvider.GetRequiredService<IFederationsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
		participationsService = serviceProvider.GetRequiredService<ITournamentParticipationsService>();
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

	public void SetData(bool isForTournament, uint? tournamentId, uint? participationId = null,
		bool isForPersonalGame = false)
	{
		if (isForTournament && (!tournamentId.HasValue || tournamentId.Value == 0))
			throw new ArgumentOutOfRangeException(nameof(tournamentId));
		if (participationId.HasValue && (!isForTournament || participationId.Value == 0))
			throw new ArgumentOutOfRangeException(nameof(participationId));
		if (isForPersonalGame && (!isForTournament || participationId.HasValue))
			throw new ArgumentException("A personal game search requires a tournament and no participation.");
		ForTournament = isForTournament;
		TournamentId = isForTournament ? tournamentId : null;
		ParticipationId = participationId;
		forPersonalGame = isForPersonalGame;
		CanCreatePlayer = !participationId.HasValue;
		onSelected = null;
	}

	public void SetDataForGame(uint tournamentId, Action<uint> selection)
	{
		SetData(true, tournamentId);
		onSelected = selection;
	}

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		try
		{
			uint? selectedFederationId = null;
			if (SelectedFederationIndex > 0 && SelectedFederationIndex <= federations.Count)
				selectedFederationId = federations[SelectedFederationIndex - 1].Id;
			federations = await federationsService.GetAllAsync();
			var federationNames = new List<string> { Text.AnyFederation };
			federationNames.AddRange(federations.Select(federation => federation.Name));
			FederationNames = federationNames;
			SelectedFederationIndex = 0;
			if (selectedFederationId.HasValue)
				SelectedFederationIndex = federations.FindIndex(federation => federation.Id == selectedFederationId.Value) + 1;
			await SearchAsync(false);
		}
		catch (Exception exception)
		{
			ClearResults();
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.LoadError);
		}
	}

	private async Task SearchAsync()
	{
		await SearchAsync(true);
	}

	private async Task SearchAsync(bool notifyNoResults)
	{
		try
		{
			if (!IdentifierText.IsNullOrWhiteSpace())
			{
				if (SelectedFederationIndex <= 0 || SelectedFederationIndex > federations.Count)
				{
					ClearResults();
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
			if (players.Count == 0 && notifyNoResults)
				await alertService.ShowToastAsync(Text.NoResults);
		}
		catch (Exception exception)
		{
			ClearResults();
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.LoadError);
		}
	}

	private void ClearResults()
	{
		players = new List<PlayerModel>();
		PlayerNames = new List<string>();
		SelectedPlayerIndex = -1;
		DuplicateWarning = string.Empty;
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
			if (onSelected is not null)
			{
				var playerId = players[SelectedPlayerIndex].Id;
				var participants = await participationsService.GetAllAsync(TournamentId!.Value);
				var participant = participants.SingleOrDefault(item => item.PlayerId == playerId);
				if (participant is not null)
				{
					onSelected(participant.Id);
					await navigationService.GoBackAsync();
				}
				else
					await navigationService.GoToCreateParticipationForGameAsync(TournamentId.Value, playerId, onSelected, true);
			}
			else if (forPersonalGame)
				await navigationService.GoToCreateOpponentFromPlayerAsync(TournamentId!.Value,
					players[SelectedPlayerIndex].Id);
			else if (ForTournament)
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
			if (onSelected is not null)
				await navigationService.GoToCreatePlayerForGameAsync(TournamentId!.Value, onSelected, true);
			else if (forPersonalGame)
			{
				var federationId = SelectedFederationIndex > 0 && SelectedFederationIndex <= federations.Count
					? (uint?)federations[SelectedFederationIndex - 1].Id : null;
				await navigationService.GoToCreatePlayerForPersonalGameAsync(
					TournamentId!.Value, SearchText, federationId, IdentifierText);
			}
			else
				await navigationService.GoToEditPlayerAsync(null, ForTournament, TournamentId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.OpenError);
		}
	}
}