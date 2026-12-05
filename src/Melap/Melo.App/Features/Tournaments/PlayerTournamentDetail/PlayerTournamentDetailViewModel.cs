namespace Melo.App.Features.Tournaments.PlayerTournamentDetail;

using Melo.App.Bases;
using Melo.App.Bases.Strings;
using Melo.App.Services.Alerts;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class PlayerTournamentDetailViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly IPlayerTournamentService playerTournamentService;
	private uint? playerTournamentId;

	public PlayerTournamentDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		playerTournamentService = serviceProvider.GetRequiredService<IPlayerTournamentService>();

		TournamentName = string.Empty;
		PlayerName = string.Empty;
	}

	[Reactive]
	public partial string TournamentName { get; set; }

	[Reactive]
	public partial string PlayerName { get; set; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();

		if (playerTournamentId is null)
			return;

		try
		{
			var playerTournament = await playerTournamentService.GetAsync(playerTournamentId.Value);

			TournamentName = playerTournament.TournamentName;
			PlayerName = playerTournament.PlayerName;
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.Error, Text.Dismiss);
		}
	}

	public void SetData(uint? playerTournamentId)
	{
		this.playerTournamentId = playerTournamentId;
	}
}
