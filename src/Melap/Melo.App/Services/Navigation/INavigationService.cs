namespace Melo.App.Services.Navigation;

using Melo.Logic.Models;

public interface INavigationService
{
	Task GoToCreateProfileAsync();
	Task GoToDashboardAsync();
	Task GoToSelectActiveProfileAsync();
	Task GoToProfilesAsync();

	/// <summary>Opens the profile creation or editing page.</summary>
	/// <param name="profileId">The profile to edit, or null to create one.</param>
	Task GoToProfileDetailAsync(uint? profileId = null);

	Task GoToSettingsAsync();
	Task GoToTournamentSearchAsync();
	Task GoToTournamentDetailAsync();
	Task GoToTournamentDetailAsync(TournamentDetailsModel tournament);
	Task GoToPlayerTournamentDetailAsync(uint? playerTournamentId = null);
	Task GoToPlayerTournamentDetailAsync(PlayerTournamentModel playerTournament);
	Task GoToCachedPlayerTournamentDetailAsync(uint cachedPlayerTournamentId);
	Task GoToSelectProfileForPlayerAsync();
	Task GoBackAsync();
}
