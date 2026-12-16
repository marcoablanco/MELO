namespace Notelo.App.Features.Players.EditPlayer;

public partial class EditPlayerPage
{
	public EditPlayerPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnPlayer.IsVisible = !ViewModel.ForTournament;
		BtnParticipation.IsVisible = ViewModel.ForTournament;
		BtnPlayer.Command = ViewModel.DetailCommand;
		BtnParticipation.Command = ViewModel.DetailCommand;
	}
}
