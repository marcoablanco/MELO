namespace Melo.App.Features.Tournaments.TournamentSearch;

using Melo.App.Bases;

public class TournamentSearchViewModel : BasePrototypeViewModel
{
	public TournamentSearchViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
	}

	public Task OpenTournamentAsync() => Navigation.GoToTournamentDetailAsync();
	public Task OpenPlayerAsync() => Navigation.GoToPlayerTournamentDetailAsync();
}
