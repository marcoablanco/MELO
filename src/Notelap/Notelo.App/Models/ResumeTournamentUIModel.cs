namespace Notelo.App.Models;

using Notelo.Logic.Models;

public class ResumeTournamentUIModel
{
	private ResumeTournamentUIModel(ResumeTournamentModel model, ReactiveCommand<uint, RxVoid> command)
	{
		Model = model.EnsureNotNull();
		Command = command.EnsureNotNull();
	}

	public ResumeTournamentModel Model { get; }
	public ReactiveCommand<uint, RxVoid> Command { get; }

	public static ResumeTournamentUIModel From(ResumeTournamentModel model, ReactiveCommand<uint, RxVoid> command)
	{
		return new ResumeTournamentUIModel(model, command);
	}
}
