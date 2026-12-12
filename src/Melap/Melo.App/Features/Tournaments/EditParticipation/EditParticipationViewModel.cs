namespace Melo.App.Features.Tournaments.EditParticipation;

using Melo.App.Bases;
using Melo.App.Services.Navigation;

public class EditParticipationViewModel : BaseViewModel
{
	public EditParticipationViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		DetailCommand = CreateCommand(serviceProvider.GetRequiredService<INavigationService>().GoToParticipationDetailAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> DetailCommand { get; }
}
