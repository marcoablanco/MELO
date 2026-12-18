namespace Notelo.App.Features.Tournaments.TournamentDetail;

public class ParticipantUIModel
{
	public ParticipantUIModel(uint id, string name, string description, ReactiveCommand<uint, RxVoid> command)
	{
		Id = id;
		Name = name;
		Description = description;
		Command = command;
	}

	public uint Id { get; }
	public string Name { get; }
	public string Description { get; }
	public ReactiveCommand<uint, RxVoid> Command { get; }
}
