namespace Melo.App.Features.Tournaments.EditTournament;

using Melo.App.Bases;
using Melo.App.Services.Navigation;

public class EditTournamentViewModel : BaseViewModel
{
	public EditTournamentViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		DetailCommand = CreateCommand(serviceProvider.GetRequiredService<INavigationService>().GoToTournamentDetailAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> DetailCommand { get; }
}
