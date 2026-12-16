namespace Notelo.App.Features.Tournaments.EditParticipation;

public partial class EditParticipationPage
{
	public EditParticipationPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnDetail.Command = ViewModel.DetailCommand;
	}
}
