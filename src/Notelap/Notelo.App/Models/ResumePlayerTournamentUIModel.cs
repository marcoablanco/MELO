namespace Notelo.App.Features.Dashboard;

using Notelo.Logic.Models;

public class ResumePlayerTournamentUIModel
{
	protected ResumePlayerTournamentUIModel(ResumePlayerTournamentModel model, ReactiveCommand<ResumePlayerTournamentModel, RxVoid> command)
	{
		Model = model;
		Command = command;
	}

	public ResumePlayerTournamentModel Model { get; }
	public ReactiveCommand<ResumePlayerTournamentModel, RxVoid> Command { get; }

	public static ResumePlayerTournamentUIModel From(ResumePlayerTournamentModel model, ReactiveCommand<ResumePlayerTournamentModel, RxVoid> command)
	{
		return new ResumePlayerTournamentUIModel(model, command);
	}
}