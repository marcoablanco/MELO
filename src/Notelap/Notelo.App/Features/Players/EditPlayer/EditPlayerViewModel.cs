namespace Notelo.App.Features.Players.EditPlayer;

using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Players.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Players;
using ReactiveUI.SourceGenerators;

public partial class EditPlayerViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;
	private readonly IPlayersService playersService;
	private PlayerModel? originalPlayer;
	private bool identifiersLoaded;
	private bool forPersonalGame;
	private bool returnThroughSearch;
	private Action<uint>? onSelected;
	private uint? playerId;
	private uint? tournamentId;

	public EditPlayerViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
		FideIdentifier = string.Empty;
		FadaIdentifier = string.Empty;
		FegaxaIdentifier = string.Empty;
		Name = string.Empty;
		BirthYearText = string.Empty;
		Gender = string.Empty;
		Club = string.Empty;
		FideKFactorText = "20";
		IsCreating = true;
		ForTournament = false;
		SaveCommand = CreateCommand(SaveAsync);
		CancelCommand = CreateCommand(navigationService.GoBackAsync);
	}

	[Reactive]
	public partial string Name { get; set; }

	[Reactive]
	public partial string BirthYearText { get; set; }

	[Reactive]
	public partial string Gender { get; set; }

	[Reactive]
	public partial string Club { get; set; }

	[Reactive]
	public partial string FideKFactorText { get; set; }

	[Reactive]
	public partial string FideIdentifier { get; set; }

	[Reactive]
	public partial string FadaIdentifier { get; set; }

	[Reactive]
	public partial string FegaxaIdentifier { get; set; }

	[Reactive]
	public partial bool IsCreating { get; private set; }

	[Reactive]
	public partial bool ForTournament { get; private set; }

	public ReactiveCommand<RxVoid, RxVoid> SaveCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CancelCommand { get; }

	public void SetData(uint? id, bool isForTournament, uint? tournamentId)
	{
		if (id.HasValue && id.Value == 0)
			throw new ArgumentOutOfRangeException(nameof(id));
		if (isForTournament && (!tournamentId.HasValue || tournamentId.Value == 0))
			throw new ArgumentOutOfRangeException(nameof(tournamentId));
		playerId = id;
		this.tournamentId = isForTournament ? tournamentId : null;
		ForTournament = isForTournament;
		IsCreating = !id.HasValue;
		forPersonalGame = false;
		onSelected = null;
	}

	public void SetDataForGame(uint id, Action<uint> selection, bool fromSearch)
	{
		SetData(null, true, id);
		onSelected = selection;
		returnThroughSearch = fromSearch;
	}

	public void SetDataForPersonalGame(uint id, string name, uint? federationId, string identifier)
	{
		SetData(null, true, id);
		forPersonalGame = true;
		Name = name;
		if (federationId == FederationModel.FideId)
			FideIdentifier = identifier;
		else if (federationId == FederationModel.FadaId)
			FadaIdentifier = identifier;
		else if (federationId == FederationModel.FegaxaId)
			FegaxaIdentifier = identifier;
	}

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		identifiersLoaded = false;
		try
		{
			if (playerId.HasValue)
			{
				originalPlayer = await playersService.GetAsync(playerId.Value);
				Name = originalPlayer.Name;
				BirthYearText = originalPlayer.BirthYear?.ToString(CultureInfo.CurrentUICulture) ?? string.Empty;
				Gender = originalPlayer.Gender ?? string.Empty;
				Club = originalPlayer.Club ?? string.Empty;
				FideKFactorText = originalPlayer.FideKFactor.ToString(CultureInfo.CurrentUICulture);
			}
			else
			{
				originalPlayer = null;
			}

			if (originalPlayer is not null)
			{
				FideIdentifier = GetIdentifier(originalPlayer.Identifiers, FederationModel.FideId);
				FadaIdentifier = GetIdentifier(originalPlayer.Identifiers, FederationModel.FadaId);
				FegaxaIdentifier = GetIdentifier(originalPlayer.Identifiers, FederationModel.FegaxaId);
			}
			identifiersLoaded = true;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.LoadError);
		}
	}

	private async Task SaveAsync()
	{
		if (!ValidateControls())
			return;

		if (!identifiersLoaded)
		{
			await alertService.ShowToastAsync(Text.LoadError);
			return;
		}

		var identifiers = originalPlayer?.Identifiers
			.Where(identifier => identifier.FederationId != FederationModel.FideId &&
								 identifier.FederationId != FederationModel.FadaId &&
								 identifier.FederationId != FederationModel.FegaxaId)
			.ToList() ?? new List<PlayerIdentifierModel>();
		AddIdentifier(identifiers, FederationModel.FideId, FideIdentifier);
		AddIdentifier(identifiers, FederationModel.FadaId, FadaIdentifier);
		AddIdentifier(identifiers, FederationModel.FegaxaId, FegaxaIdentifier);
		if (!await ConfirmDuplicateIdentifiersAsync(identifiers))
			return;

		uint savedId;
		try
		{
			var player = new PlayerModel
			{
				Id = playerId ?? 0,
				Name = Name.Trim(),
				BirthYear = ParseOptionalInteger(BirthYearText),
				Gender = Normalize(Gender),
				Club = Normalize(Club),
				FideKFactor = int.Parse(FideKFactorText, NumberStyles.None, CultureInfo.CurrentUICulture),
				IsFavorite = originalPlayer?.IsFavorite ?? false,
				Identifiers = identifiers
			};
			savedId = await playersService.SaveAsync(player);
			playerId = savedId;
			player.Id = savedId;
			originalPlayer = player;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			if (exception is DbException { Error: DbErrorEnum.InUse })
				await alertService.ShowToastAsync(Text.IdentifierInUse);
			else
				await alertService.ShowToastAsync(Text.SaveError);
			return;
		}

		try
		{
			await navigationService.GoBackAsync();
			if (onSelected is not null)
				await navigationService.GoToCreateParticipationForGameAsync(tournamentId!.Value, savedId,
					onSelected, returnThroughSearch);
			else if (forPersonalGame)
				await navigationService.GoToCreateOpponentFromPlayerAsync(tournamentId!.Value, savedId);
			else if (ForTournament)
				await navigationService.GoToEditParticipationAsync(tournamentId!.Value, null, savedId);
			else if (IsCreating)
				await navigationService.GoToPlayerDetailAsync(savedId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.SavedNavigationError);
		}
	}

	private async Task<bool> ConfirmDuplicateIdentifiersAsync(List<PlayerIdentifierModel> identifiers)
	{
		try
		{
			foreach (var identifier in identifiers)
			{
				var matches = await playersService.FindByIdentifierAsync(identifier.FederationId, identifier.Identifier);
				if (matches.Any(player => player.Id != (playerId ?? 0)))
				{
					return await alertService.ShowConfirmationAsync(Text.DuplicateConfirmationTitle,
						Text.DuplicateCandidates, Text.SavePlayer, Text.Cancel);
				}

			}
			return true;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.LoadError);
			return false;
		}
	}

	private string GetIdentifier(List<PlayerIdentifierModel> identifiers, uint federationId)
	{
		return identifiers.SingleOrDefault(identifier => identifier.FederationId == federationId)?.Identifier ?? string.Empty;
	}

	private void AddIdentifier(List<PlayerIdentifierModel> identifiers, uint federationId, string value)
	{
		if (!value.IsNullOrWhiteSpace())
			identifiers.Add(new PlayerIdentifierModel { FederationId = federationId, Identifier = value.Trim() });
	}

	private int? ParseOptionalInteger(string value)
	{
		if (value.IsNullOrWhiteSpace())
			return null;
		return int.Parse(value, NumberStyles.None, CultureInfo.CurrentUICulture);
	}

	private string? Normalize(string value)
	{
		return value.IsNullOrWhiteSpace() ? null : value.Trim();
	}
}
