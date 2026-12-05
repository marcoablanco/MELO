namespace Melo.Logic.Models;

using Melo.Logic.Services.Database.Models;

public class PlayerTournamentModel
{
	public PlayerTournamentModel(string tournamentName, List<TournamentGameModel> games, string playerName = "", int? fideRating = null, int? nationalRating = null, DateOnly? startDate = null, DateOnly? endDate = null, uint? dbPlayerTournamentId = null, uint? dbProfileId = null, string chrTournamentId = "", string chrPlayerNumber = "", string chrUrl = "", DateTimeOffset? updatedAt = null)
	{
		TournamentName = tournamentName;
		Games = games;
		PlayerName = playerName;
		FideRating = fideRating;
		NationalRating = nationalRating;
		StartDate = startDate;
		EndDate = endDate;
		DbPlayerTournamentId = dbPlayerTournamentId;
		DbProfileId = dbProfileId;
		ChrTournamentId = chrTournamentId;
		ChrPlayerNumber = chrPlayerNumber;
		ChrUrl = chrUrl;
		UpdatedAt = updatedAt;
	}

	public uint? DbPlayerTournamentId { get; }
	public uint? DbProfileId { get; set; }
	public string ChrTournamentId { get; set; }
	public string ChrPlayerNumber { get; set; }
	public string ChrUrl { get; set; }
	public DateTimeOffset? UpdatedAt { get; set; }
	public string TournamentName { get; }
	public List<TournamentGameModel> Games { get; }
	public string PlayerName { get; }
	public int? FideRating { get; }
	public int? NationalRating { get; }
	public DateOnly? StartDate { get; }
	public DateOnly? EndDate { get; }

	internal static PlayerTournamentModel From(PlayerTournamentDb playerTournament)
	{
		playerTournament.EnsureNotNull();
		playerTournament.ChrTournamentId.EnsureNotNullOrEmpty();
		playerTournament.ChrPlayerNumber.EnsureNotNullOrEmpty();

		var games = playerTournament.Games
									.OrderBy(g => g.Round)
									.Select(g => new TournamentGameModel(g.Round, g.Opponent, g.Result, g.OpponentFideRating, g.OpponentNationalRating))
									.ToList();

		return new PlayerTournamentModel(playerTournament.TournamentName, games, playerTournament.PlayerName, playerTournament.FideRating, playerTournament.NationalRating, playerTournament.StartDate, playerTournament.EndDate, playerTournament.Id, playerTournament.ProfileId, playerTournament.ChrTournamentId, playerTournament.ChrPlayerNumber, playerTournament.ChrUrl, playerTournament.UpdatedAt);
	}
}