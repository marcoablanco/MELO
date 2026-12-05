namespace Melo.App.Features.Tournaments.TournamentDetail;

using Melo.App.Bases;

public class TournamentDetailViewModel : BasePrototypeViewModel
{
	public TournamentDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
	}

	public Task OpenPlayerAsync() => Navigation.GoToPlayerTournamentDetailAsync();
	public Task AssociateAsync() => Navigation.GoToSelectProfileForPlayerAsync();
}
