namespace Melo.App.Features.Tournaments.EditTournament;

public partial class EditTournamentPage
{
	public EditTournamentPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnDetail.Command = ViewModel.DetailCommand;
	}
}
