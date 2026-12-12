namespace Melo.App.Features.Tournaments.ParticipationDetail;

using Melo.App.Bases;
using Melo.App.Services.Navigation;

public class ParticipationDetailViewModel : BaseViewModel
{
	public ParticipationDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		EditCommand = CreateCommand(serviceProvider.GetRequiredService<INavigationService>().GoToEditParticipationAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
}
