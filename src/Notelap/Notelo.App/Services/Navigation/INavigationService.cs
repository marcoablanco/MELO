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
	Task GoToPersonalGamesAsync(uint tournamentId, uint roundId, uint participationId);
	Task GoToAddPersonalGameAsync(uint tournamentId, uint participationId);
	Task GoToAddPersonalSoloAsync(uint tournamentId, uint participationId);
	Task GoToSearchPlayerForGameAsync(uint tournamentId, Action<uint> onSelected);
	Task GoToCreatePlayerForGameAsync(uint tournamentId, Action<uint> onSelected, bool fromSearch);
	Task GoToCreateParticipationForGameAsync(uint tournamentId, uint playerId, Action<uint> onSelected, bool returnThroughSearch);
	Task GoToParticipationDetailAsync(uint tournamentId, uint participationId);
	Task GoToEditParticipationAsync(uint tournamentId, uint? participationId, uint? playerId);
	Task GoToCreateOpponentAsync(uint tournamentId);
	Task GoToCreateOpponentFromPlayerAsync(uint tournamentId, uint playerId);
	Task GoToSearchPlayerAsync();
	Task GoToSearchPlayerForTournamentAsync(uint tournamentId);
	Task GoToSearchPlayerForPersonalGameAsync(uint tournamentId);
	Task GoToSearchPlayerForParticipationAsync(uint tournamentId, uint participationId);
	Task GoToEditPlayerAsync(uint? playerId, bool isForTournament, uint? tournamentId);
	Task GoToCreatePlayerForPersonalGameAsync(uint tournamentId, string name, uint? federationId, string identifier);
	Task GoToPlayerDetailAsync(uint playerId);
	Task GoBackAsync();
}