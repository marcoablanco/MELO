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

		BtnPlayer.Command = ViewModel.OpenPlayerCommand;
		BtnAssociate.Command = ViewModel.AssociateCommand;
	}
}
