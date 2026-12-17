namespace Notelo.App.Features.Players.EditPlayer;

using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Players.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Federations;
using Notelo.Logic.Services.Players;
using ReactiveUI.SourceGenerators;

public partial class EditPlayerViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly IFederationsService federationsService;
	private readonly INavigationService navigationService;
	private readonly IPlayersService playersService;
	private List<FederationModel> federations;
	private List<PlayerIdentifierModel> identifiers;
	private PlayerModel? originalPlayer;
	private uint? playerId;
	private uint? tournamentId;

	public EditPlayerViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		federationsService = serviceProvider.GetRequiredService<IFederationsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
		federations = new List<FederationModel>();
		identifiers = new List<PlayerIdentifierModel>();
		FederationNames = new List<string>();
		IdentifierNames = new List<string>();
		Name = string.Empty;
		BirthYearText = string.Empty;
		Gender = string.Empty;
		Club = string.Empty;
		FideKFactorText = "20";
		IdentifierText = string.Empty;
		SelectedFederationIndex = 0;
		SelectedIdentifierIndex = -1;
		IdentifiersDisplay = string.Empty;
		IsCreating = true;
		ForTournament = false;
		SaveCommand = CreateCommand(SaveAsync);
		AddIdentifierCommand = CreateCommand(AddIdentifierAsync);
		RemoveIdentifierCommand = CreateCommand(RemoveIdentifierAsync);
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
	public partial string IdentifierText { get; set; }

	[Reactive]
	public partial List<string> FederationNames { get; private set; }

	[Reactive]
	public partial int SelectedFederationIndex { get; set; }

	[Reactive]
	public partial List<string> IdentifierNames { get; private set; }

	[Reactive]
	public partial int SelectedIdentifierIndex { get; set; }

	[Reactive]
	public partial string IdentifiersDisplay { get; private set; }

	[Reactive]
	public partial bool IsCreating { get; private set; }

	[Reactive]
	public partial bool ForTournament { get; private set; }

	public ReactiveCommand<RxVoid, RxVoid> SaveCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> AddIdentifierCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> RemoveIdentifierCommand { get; }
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
	}

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		try
		{
			federations = await federationsService.GetAllAsync();
			FederationNames = new List<string> { Text.SelectFederation };
			FederationNames.AddRange(federations.Select(federation => federation.Name));
			if (playerId.HasValue)
			{
				originalPlayer = await playersService.GetAsync(playerId.Value);
				Name = originalPlayer.Name;
				BirthYearText = originalPlayer.BirthYear?.ToString(CultureInfo.CurrentUICulture) ?? string.Empty;
				Gender = originalPlayer.Gender ?? string.Empty;
				Club = originalPlayer.Club ?? string.Empty;
				FideKFactorText = originalPlayer.FideKFactor.ToString(CultureInfo.CurrentUICulture);
				identifiers = originalPlayer.Identifiers;
			}
			else
			{
				originalPlayer = null;
				identifiers = new List<PlayerIdentifierModel>();
			}

			SelectedFederationIndex = 0;
			IdentifierText = string.Empty;
			SelectedIdentifierIndex = -1;
			UpdateIdentifierDisplay();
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

		if (!await ConfirmDuplicateIdentifiersAsync())
			return;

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
			var savedId = await playersService.SaveAsync(player);
			if (ForTournament)
				await navigationService.GoToEditParticipationAsync(tournamentId!.Value, null, savedId);
			else
				await navigationService.GoToPlayerDetailAsync(savedId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			if (exception is Notelo.Logic.Services.Database.Exceptions.DbException
				{ Error: Notelo.Logic.Services.Database.Exceptions.DbErrorEnum.InUse })
				await alertService.ShowToastAsync(Text.IdentifierInUse);
			else
				await alertService.ShowToastAsync(Text.SaveError);
		}
	}

	private async Task<bool> ConfirmDuplicateIdentifiersAsync()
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

	private async Task AddIdentifierAsync()
	{
		if (SelectedFederationIndex <= 0 || SelectedFederationIndex > federations.Count)
		{
			await alertService.ShowToastAsync(Text.FederationRequired);
			return;
		}
		if (IdentifierText.IsNullOrWhiteSpace())
		{
			await alertService.ShowToastAsync(Text.IdentifierRequired);
			return;
		}

		var federation = federations[SelectedFederationIndex - 1];
		var identifier = identifiers.SingleOrDefault(item => item.FederationId == federation.Id);
		if (identifier is null)
		{
			identifiers.Add(new PlayerIdentifierModel
			{
				FederationId = federation.Id,
				FederationName = federation.Name,
				Identifier = IdentifierText.Trim()
			});
		}
		else
		{
			identifier.Identifier = IdentifierText.Trim();
		}
		IdentifierText = string.Empty;
		SelectedFederationIndex = 0;
		SelectedIdentifierIndex = -1;
		UpdateIdentifierDisplay();
	}

	private async Task RemoveIdentifierAsync()
	{
		if (SelectedIdentifierIndex < 0 || SelectedIdentifierIndex >= identifiers.Count)
		{
			await alertService.ShowToastAsync(Text.SelectIdentifierFirst);
			return;
		}

		identifiers.RemoveAt(SelectedIdentifierIndex);
		SelectedIdentifierIndex = -1;
		UpdateIdentifierDisplay();
	}

	private void UpdateIdentifierDisplay()
	{
		var items = identifiers.Select(identifier =>
		{
			var federationName = identifier.FederationName;
			if (federationName.IsNullOrWhiteSpace())
				federationName = federations.SingleOrDefault(item => item.Id == identifier.FederationId)?.Name;
			return $"{federationName}: {identifier.Identifier}";
		}).ToList();
		IdentifierNames = items;
		IdentifiersDisplay = items.Count == 0 ? Text.NoIdentifiers : string.Join(Environment.NewLine, items);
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
