namespace Notelo.App.Features.Tournaments.TournamentDetail;

public class ParticipantUIModel
{
	public ParticipantUIModel(uint id, string description, ReactiveCommand<uint, RxVoid> command)
	{
		Id = id;
		Description = description;
		Command = command;
	}

	public uint Id { get; }
	public string Description { get; }
	public ReactiveCommand<uint, RxVoid> Command { get; }
}
