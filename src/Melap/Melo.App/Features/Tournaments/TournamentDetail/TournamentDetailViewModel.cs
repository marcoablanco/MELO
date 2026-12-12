namespace Melo.App.Features.Tournaments.TournamentDetail;

using Melo.App.Bases;
using Melo.App.Services.Navigation;

public class TournamentDetailViewModel : BaseViewModel
{
	public TournamentDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		var navigation = serviceProvider.GetRequiredService<INavigationService>();
		EditCommand = CreateCommand(navigation.GoToEditTournamentAsync);
		SearchPlayerCommand = CreateCommand(navigation.GoToSearchPlayerForTournamentAsync);
		ParticipationCommand = CreateCommand(navigation.GoToParticipationDetailAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SearchPlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> ParticipationCommand { get; }
}
