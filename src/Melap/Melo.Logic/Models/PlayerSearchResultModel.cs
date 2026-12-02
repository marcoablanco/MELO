namespace Melo.Logic.Models;

public sealed record PlayerSearchResultModel(
	IReadOnlyList<TournamentParticipationModel> Participations,
	bool MayBeTruncated);
