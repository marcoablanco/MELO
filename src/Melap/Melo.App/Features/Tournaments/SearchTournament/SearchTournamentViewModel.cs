namespace Melo.App.Features.Tournaments.SearchTournament;

using Melo.App.Bases;
using Melo.App.Services.Navigation;

public class SearchTournamentViewModel : BaseViewModel
{
	public SearchTournamentViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		OpenCommand = CreateCommand(serviceProvider.GetRequiredService<INavigationService>().GoToTournamentDetailAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> OpenCommand { get; }
}
