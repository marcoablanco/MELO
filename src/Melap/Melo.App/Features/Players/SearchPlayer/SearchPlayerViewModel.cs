namespace Melo.App.Features.Players.SearchPlayer;

using Melo.App.Bases;
using Melo.App.Services.Navigation;

public class SearchPlayerViewModel : BaseViewModel
{
	private readonly INavigationService navigation;

	public SearchPlayerViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		navigation = serviceProvider.GetRequiredService<INavigationService>();
		OpenCommand = CreateCommand(OpenAsync);
		CreatePlayerCommand = CreateCommand(CreateAsync);
	}

	public bool ForTournament { get; private set; }
	public ReactiveCommand<RxVoid, RxVoid> OpenCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CreatePlayerCommand { get; }

	public void SetContext(bool isForTournament)
	{
		ForTournament = isForTournament;
	}

	private Task OpenAsync()
	{
		if (ForTournament)
			return navigation.GoToEditParticipationAsync();

		return navigation.GoToPlayerDetailAsync();
	}

	private Task CreateAsync()
	{
		if (ForTournament)
			return navigation.GoToEditPlayerForTournamentAsync();

		return navigation.GoToEditPlayerAsync();
	}
}
