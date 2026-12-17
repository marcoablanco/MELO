namespace Notelo.App.Features.Tournaments.TournamentDetail;

using Notelo.App.Bases;
using Notelo.App.Services.Navigation;
using Notelo.App.Services.Alerts;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class TournamentDetailViewModel : BaseViewModel
{
	private readonly INavigationService navigationService;
	private readonly ITournamentsService tournamentsService;
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private uint tournamentId;
	private TournamentModel? tournament;

	public TournamentDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		Name = string.Empty;
		EditCommand = CreateCommand(EditAsync);
		DeleteCommand = CreateCommand(DeleteAsync);
		SearchPlayerCommand = CreateCommand(navigationService.GoToSearchPlayerForTournamentAsync);
		ParticipationCommand = CreateCommand(navigationService.GoToParticipationDetailAsync);
	}

	[Reactive]
	public partial string Name { get; private set; }

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> DeleteCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SearchPlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> ParticipationCommand { get; }

	/// <param name="id">Identifier of the tournament to display.</param>
	public void SetData(uint id)
	{
		if (id == 0)
			throw new ArgumentOutOfRangeException(nameof(id));
		tournamentId = id;
	}

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		try
		{
			tournament = await tournamentsService.GetAsync(tournamentId);
			Name = tournament.Name;
		}
		catch (Exception exception)
		{
			tournament = null;
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Strings.Text.TournamentLoadError);
		}
	}

	private async Task EditAsync()
	{
		if (tournament is null)
		{
			await alertService.ShowToastAsync(Strings.Text.TournamentLoadError);
			return;
		}
		await navigationService.GoToEditTournamentAsync(tournament);
	}

	private async Task DeleteAsync()
	{
		var confirmed = await alertService.ShowConfirmationAsync(Strings.Text.DetailTitle,
																 Strings.Text.TournamentDeleteConfirm,
																 Strings.Text.DeleteTournament,
																 Strings.Text.Cancel);
		if (!confirmed)
			return;

		try
		{
			await tournamentsService.DeleteAsync(tournamentId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Strings.Text.TournamentDeleteError);
			return;
		}

		try
		{
			await navigationService.GoBackAsync();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Strings.Text.TournamentDeleteNavigationError);
		}
	}
}
