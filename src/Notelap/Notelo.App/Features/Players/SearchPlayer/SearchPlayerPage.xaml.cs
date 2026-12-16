namespace Notelo.App.Features.Players.SearchPlayer;

public partial class SearchPlayerPage
{
	public SearchPlayerPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnOpen.IsVisible = !ViewModel.ForTournament;
		BtnSelect.IsVisible = ViewModel.ForTournament;
		BtnOpen.Command = ViewModel.OpenCommand;
		BtnSelect.Command = ViewModel.OpenCommand;
		BtnCreate.Command = ViewModel.CreatePlayerCommand;
	}
}
