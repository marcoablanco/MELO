namespace Melo.App.Features.Players.PlayerDetail;

using Melo.App.Bases;
using Melo.App.Services.Navigation;

public class PlayerDetailViewModel : BaseViewModel
{
	public PlayerDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		var navigation = serviceProvider.GetRequiredService<INavigationService>();
		EditCommand = CreateCommand(navigation.GoToEditPlayerAsync);
		TournamentCommand = CreateCommand(navigation.GoToTournamentDetailAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> TournamentCommand { get; }
}
