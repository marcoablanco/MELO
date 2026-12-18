namespace Notelo.Logic.Services.Ratings;

using Notelo.Logic.Models;

internal class TournamentRatingSnapshotModel
{
	public TournamentRatingSnapshotModel()
	{
		Tournament = new TournamentModel();
		Participants = new List<ParticipationModel>();
		Games = new List<TournamentRatingGameModel>();
	}

	public TournamentModel Tournament { get; set; }
	public List<ParticipationModel> Participants { get; set; }
	public List<TournamentRatingGameModel> Games { get; set; }
}
