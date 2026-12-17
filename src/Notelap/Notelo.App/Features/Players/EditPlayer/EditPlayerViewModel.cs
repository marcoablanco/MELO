namespace Notelo.App.Features.Players.EditPlayer;

using Notelo.App.Bases;
using Notelo.App.Services.Navigation;

public class EditPlayerViewModel : BaseViewModel
{
	private readonly INavigationService navigationService;

	public EditPlayerViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		DetailCommand = CreateCommand(DetailAsync);
	}

	public bool ForTournament { get; private set; }
	public ReactiveCommand<RxVoid, RxVoid> DetailCommand { get; }

	/// <param name="isForTournament">True when adding a player to a tournament; false otherwise.</param>
	public void SetData(bool isForTournament)
	{
		ForTournament = isForTournament;
	}

	private Task DetailAsync()
	{
		if (ForTournament)
			return navigationService.GoToEditParticipationAsync();

		return navigationService.GoToPlayerDetailAsync();
	}
}
