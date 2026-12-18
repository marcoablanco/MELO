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
	Task GoToRoundsAsync(uint tournamentId);
	Task GoToGamesAsync(uint tournamentId, uint roundId);
	Task GoToParticipationDetailAsync(uint tournamentId, uint participationId);
	Task GoToEditParticipationAsync(uint tournamentId, uint? participationId, uint? playerId);
	Task GoToSearchPlayerAsync();
	Task GoToSearchPlayerForTournamentAsync(uint tournamentId);
	Task GoToSearchPlayerForParticipationAsync(uint tournamentId, uint participationId);
	Task GoToEditPlayerAsync(uint? playerId, bool isForTournament, uint? tournamentId);
	Task GoToPlayerDetailAsync(uint playerId);
	Task GoBackAsync();
}