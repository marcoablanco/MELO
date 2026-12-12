namespace Melo.App.Services.Navigation;

public interface INavigationService
{
	Task GoToDashboardAsync();
	Task GoToSettingsAsync();
	Task GoToSearchTournamentAsync();
	Task GoToEditTournamentAsync();
	Task GoToTournamentDetailAsync();
	Task GoToParticipationDetailAsync();
	Task GoToEditParticipationAsync();
	Task GoToSearchPlayerAsync();
	Task GoToSearchPlayerForTournamentAsync();
	Task GoToEditPlayerAsync();
	Task GoToEditPlayerForTournamentAsync();
	Task GoToPlayerDetailAsync();
	Task GoBackAsync();
}
