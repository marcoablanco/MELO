namespace Notelo.App.Services.Navigation;

using Notelo.Logic.Models;

public interface INavigationService
{
	Task GoToDashboardAsync();
	Task GoToSettingsAsync();
	Task GoToSearchTournamentAsync();
	Task GoToCreateTournamentAsync();
	Task GoToEditTournamentAsync(TournamentModel tournament);
	Task GoToTournamentDetailAsync(uint tournamentId);
	Task GoToParticipationDetailAsync();
	Task GoToEditParticipationAsync();
	Task GoToSearchPlayerAsync();
	Task GoToSearchPlayerForTournamentAsync();
	Task GoToEditPlayerAsync();
	Task GoToEditPlayerForTournamentAsync();
	Task GoToPlayerDetailAsync();
	Task GoToSearchFederationAsync();
	Task GoToEditFederationAsync(FederationModel? federation);
	Task GoBackAsync();
}
