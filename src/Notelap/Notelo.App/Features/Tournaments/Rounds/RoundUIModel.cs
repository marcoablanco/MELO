namespace Notelo.App.Features.Tournaments.Rounds;

public class RoundUIModel
{
	public RoundUIModel(uint id, string description, ReactiveCommand<uint, RxVoid> command)
	{
		Id = id;
		Description = description;
		Command = command;
	}

	public uint Id { get; }
	public string Description { get; }
	public ReactiveCommand<uint, RxVoid> Command { get; }
}
