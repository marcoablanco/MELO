namespace Notelo.Logic.Models;

public class ResumeTournamentModel
{
	public ResumeTournamentModel(uint id, string name, DateOnly startDate)
	{
		Id = id;
		Name = name.EnsureNotNullOrEmpty();
		StartDate = startDate;
	}

	public uint Id { get; }
	public string Name { get; }
	public DateOnly StartDate { get; }
}
