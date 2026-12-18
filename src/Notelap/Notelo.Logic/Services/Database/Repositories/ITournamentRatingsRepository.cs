namespace Notelo.Logic.Services.Database.Repositories;

using Notelo.Logic.Models;
using Notelo.Logic.Services.Ratings;

internal interface ITournamentRatingsRepository
{
	Task<List<ParticipationModel>> CalculateAsync(uint tournamentId, Func<TournamentRatingSnapshotModel, Task> calculate);
}
