namespace Notelo.Logic.Models;

public class PlayerTournamentModel
{
	private readonly List<TournamentGameModel> games;

	public PlayerTournamentModel(string tournamentName, string playerName = "", int? fideRating = null, int? nationalRating = null, DateOnly? startDate = null, DateOnly? endDate = null, uint? dbPlayerTournamentId = null, uint? dbProfileId = null, string chrTournamentId = "", string chrPlayerNumber = "", string chrUrl = "", DateTimeOffset? updatedAt = null, string? location = null)
	{
		TournamentName = tournamentName;
		games = new List<TournamentGameModel>();
		Games = games.AsReadOnly();
		PlayerName = playerName;
		FideRating = fideRating;
		FideKFactor = 20;
		NationalRating = nationalRating;
		StartDate = startDate;
		EndDate = endDate;
		Location = location;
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
	public decimal? FideRatingChange { get; set; }
	public decimal? NationalRatingChange { get; set; }
	public int FideKFactor { get; set; }
	public int? NationalKFactor { get; set; }
	public TimeSpan? GameDuration { get; set; }
	public TimeSpan? GameIncrement { get; set; }
	public string TournamentName { get; }
	public IReadOnlyList<TournamentGameModel> Games { get; }
	public string PlayerName { get; }
	public int? FideRating { get; }
	public int? NationalRating { get; }
	public DateOnly? StartDate { get; }
	public DateOnly? EndDate { get; }
	public string? Location { get; }

	public void AddGame(TournamentGameModel game)
	{
		game.EnsureNotNull();
		game.EnsureThat(value => ReferenceEquals(value.PlayerTournament, this), "The game belongs to a different player tournament.");
		games.Add(game);
	}
}