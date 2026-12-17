namespace Notelo.App.Features.Players.SearchPlayer;

using Notelo.App.Bases;
using Notelo.App.Services.Navigation;

public class SearchPlayerViewModel : BaseViewModel
{
	private readonly INavigationService navigationService;

	public SearchPlayerViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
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
			return navigationService.GoToEditParticipationAsync();

		return navigationService.GoToPlayerDetailAsync();
	}

	private Task CreateAsync()
	{
		if (ForTournament)
			return navigationService.GoToEditPlayerForTournamentAsync();

		return navigationService.GoToEditPlayerAsync();
	}
}
