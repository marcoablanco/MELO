namespace Melo.App.Features.Tournaments.TournamentDetail;

public partial class TournamentDetailPage
{
	public TournamentDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnEdit.Command = ViewModel.EditCommand;
		BtnSearchPlayer.Command = ViewModel.SearchPlayerCommand;
		BtnParticipation.Command = ViewModel.ParticipationCommand;
	}
}
