namespace Melo.App.Features.Players.EditPlayer;

using Melo.App.Bases;
using Melo.App.Services.Navigation;

public class EditPlayerViewModel : BaseViewModel
{
	private readonly INavigationService navigation;

	public EditPlayerViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		navigation = serviceProvider.GetRequiredService<INavigationService>();
		DetailCommand = CreateCommand(DetailAsync);
	}

	public bool ForTournament { get; private set; }
	public ReactiveCommand<RxVoid, RxVoid> DetailCommand { get; }

	public void SetContext(bool isForTournament)
	{
		ForTournament = isForTournament;
	}

	private Task DetailAsync()
	{
		if (ForTournament)
			return navigation.GoToEditParticipationAsync();

		return navigation.GoToPlayerDetailAsync();
	}
}
