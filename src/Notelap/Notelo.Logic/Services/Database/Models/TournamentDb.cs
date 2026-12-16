namespace Notelo.Logic.Services.Database.Models;

using Notelo.Logic.Models;

public class TournamentDb
{
	public TournamentDb()
	{
		Name = string.Empty;
	}

	public uint Id { get; set; }
	public string Name { get; set; }
	public DateOnly StartDate { get; set; }
	public DateOnly? EndDate { get; set; }
	public string? Location { get; set; }
	public TimeSpan? GameDuration { get; set; }
	public TimeSpan? GameIncrement { get; set; }
	public bool IsFide { get; set; }
	public uint? NationalFederationId { get; set; }
	public int? NationalKFactor { get; set; }

	public static TournamentDb FromModel(TournamentModel tournament)
	{
		return new TournamentDb
		{
			Id = tournament.Id,
			Name = tournament.Name,
			StartDate = tournament.StartDate,
			EndDate = tournament.EndDate,
			Location = tournament.Location,
			GameDuration = tournament.GameDuration,
			GameIncrement = tournament.GameIncrement,
			IsFide = tournament.IsFide,
			NationalFederationId = tournament.NationalFederationId,
			NationalKFactor = tournament.NationalKFactor
		};
	}

	public TournamentModel ToModel()
	{
		return new TournamentModel
		{
			Id = Id,
			Name = Name,
			StartDate = StartDate,
			EndDate = EndDate,
			Location = Location,
			GameDuration = GameDuration,
			GameIncrement = GameIncrement,
			IsFide = IsFide,
			NationalFederationId = NationalFederationId,
			NationalKFactor = NationalKFactor
		};
	}
}
