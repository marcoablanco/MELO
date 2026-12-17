namespace Notelo.App.Features.Tournaments.ParticipationDetail;

using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class ParticipationDetailViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;
	private readonly ITournamentParticipationsService participationsService;
	private uint tournamentId;
	private uint participationId;

	public ParticipationDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		participationsService = serviceProvider.GetRequiredService<ITournamentParticipationsService>();
		Name = string.Empty;
		Details = string.Empty;
		IsLinked = false;
		EditCommand = CreateCommand(EditAsync);
		LinkPlayerCommand = CreateCommand(LinkPlayerAsync);
		MakeAnonymousCommand = CreateCommand(MakeAnonymousAsync);
	}

	[Reactive]
	public partial string Name { get; private set; }

	[Reactive]
	public partial string Details { get; private set; }

	[Reactive]
	public partial bool IsLinked { get; private set; }

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> LinkPlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> MakeAnonymousCommand { get; }

	public void SetData(uint id, uint participation)
	{
		if (id == 0 || participation == 0)
			throw new ArgumentOutOfRangeException(nameof(id));
		tournamentId = id;
		participationId = participation;
	}

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		await LoadAsync();
	}

	private async Task LoadAsync()
	{
		try
		{
			var participation = await participationsService.GetAsync(tournamentId, participationId, null);
			Name = participation.PlayerName;
			Details = string.Format(CultureInfo.CurrentUICulture, Text.ParticipationDetailsFormat,
				participation.PlayerName,
				participation.Club ?? Text.Unavailable,
				Format(participation.FideRating),
				Format(participation.FideKFactor),
				Format(participation.FideRatingChange),
				Format(participation.FadaRating),
				Format(participation.FadaKFactor),
				Format(participation.FadaRatingChange));
			IsLinked = participation.PlayerId.HasValue;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationLoadError);
		}
	}

	private async Task EditAsync()
	{
		try
		{
			await navigationService.GoToEditParticipationAsync(tournamentId, participationId, null);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private async Task MakeAnonymousAsync()
	{
		if (!IsLinked)
			return;
		var confirmed = await alertService.ShowConfirmationAsync(Text.MakeAnonymous,
			Text.MakeAnonymousConfirm, Text.MakeAnonymous, Text.Cancel);
		if (!confirmed)
			return;

		try
		{
			await participationsService.MakeAnonymousAsync(tournamentId, participationId);
			await LoadAsync();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationSaveError);
		}
	}

	private async Task LinkPlayerAsync()
	{
		if (IsLinked)
			return;
		try
		{
			await navigationService.GoToSearchPlayerForParticipationAsync(tournamentId, participationId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private string Format(int? value)
	{
		return value?.ToString(CultureInfo.CurrentUICulture) ?? Text.NoRating;
	}

	private string Format(decimal? value)
	{
		return value?.ToString("0.##", CultureInfo.CurrentUICulture) ?? Text.Unavailable;
	}
}