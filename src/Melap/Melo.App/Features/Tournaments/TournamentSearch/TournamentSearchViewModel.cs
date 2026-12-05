namespace Melo.App.Features.Tournaments.TournamentSearch;

using Melo.App.Bases;

public class TournamentSearchViewModel : BasePrototypeViewModel
{
	public TournamentSearchViewModel(IServiceProvider services) : base(services)
	{
	}

	public Task OpenTournamentAsync() => Navigation.GoToTournamentDetailAsync();
	public Task OpenPlayerAsync() => Navigation.GoToPlayerTournamentDetailAsync();
}
