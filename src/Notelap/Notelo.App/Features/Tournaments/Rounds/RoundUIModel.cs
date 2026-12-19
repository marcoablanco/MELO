namespace Notelo.App.Features.Tournaments.Rounds;

public class RoundUIModel
{
	public RoundUIModel(uint id, string description, ReactiveCommand<uint, RxVoid> command,
		string? title = null, string? ratingEstimate = null)
	{
		Id = id;
		Description = description;
		Command = command;
		Title = title;
		RatingEstimate = ratingEstimate;
	}

	public uint Id { get; }
	public string? Title { get; }
	public string Description { get; }
	public string? RatingEstimate { get; }
	public ReactiveCommand<uint, RxVoid> Command { get; }
}
