namespace Notelo.Logic.Services.Analytics;

public enum EventEnum
{
	AppStart,
	AppResume,
	AppSleep,

	PageView,

	OpenParticipation,
	SearchPaticipation,
	OpenLinkTournament,
	OpenTournamentSearch,
	OpenSettings,

	TournamentEditSaved,
	TournamentEditCanceled
}