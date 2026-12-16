namespace Notelo.App.Features.Players.PlayerDetail;

public partial class PlayerDetailPage
{
	public PlayerDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnEdit.Command = ViewModel.EditCommand;
		BtnTournament.Command = ViewModel.TournamentCommand;
	}
}
