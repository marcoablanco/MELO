namespace Notelo.App.Features.Players.PlayerDetail;

using Notelo.App.Bases;
using Notelo.App.Services.Navigation;

public class PlayerDetailViewModel : BaseViewModel
{
	public PlayerDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		var navigation = serviceProvider.GetRequiredService<INavigationService>();
		EditCommand = CreateCommand(navigation.GoToEditPlayerAsync);
		TournamentCommand = CreateCommand(navigation.GoToSearchTournamentAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> TournamentCommand { get; }
}
