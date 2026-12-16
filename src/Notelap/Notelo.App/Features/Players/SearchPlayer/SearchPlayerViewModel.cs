namespace Notelo.App.Features.Players.SearchPlayer;

using Notelo.App.Bases;
using Notelo.App.Services.Navigation;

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

	/// <param name="isForTournament">True when selecting a player for a tournament; false otherwise.</param>
	public void SetData(bool isForTournament)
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
