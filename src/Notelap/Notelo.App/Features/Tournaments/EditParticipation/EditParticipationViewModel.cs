namespace Notelo.App.Features.Tournaments.EditParticipation;

using Notelo.App.Bases;
using Notelo.App.Services.Navigation;

public class EditParticipationViewModel : BaseViewModel
{
	public EditParticipationViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		DetailCommand = CreateCommand(serviceProvider.GetRequiredService<INavigationService>().GoToParticipationDetailAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> DetailCommand { get; }
}
