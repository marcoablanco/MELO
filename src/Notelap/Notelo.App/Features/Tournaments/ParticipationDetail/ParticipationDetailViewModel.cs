namespace Notelo.App.Features.Tournaments.ParticipationDetail;

using Notelo.App.Bases;
using Notelo.App.Services.Navigation;

public class ParticipationDetailViewModel : BaseViewModel
{
	public ParticipationDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		EditCommand = CreateCommand(serviceProvider.GetRequiredService<INavigationService>().GoToEditParticipationAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
}
