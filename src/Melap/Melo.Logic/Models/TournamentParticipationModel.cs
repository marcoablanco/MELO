namespace Melo.Logic.Models;

public sealed record TournamentParticipationModel(
	string PlayerName,
	string NationalId,
	string FideId,
	string Club,
	string Federation,
	string TournamentName,
	string EndDate,
	string Rank,
	string Rounds,
	string PlayerCount,
	Uri PlayerUrl,
	Uri TournamentUrl);
