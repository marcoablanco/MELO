namespace Melo.App.Features.Tournaments;

public partial class TournamentSearchPage
{
	public TournamentSearchPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnSearch.Command = ReactiveCommand.Create(() => { Results.IsVisible = true; });
		BtnTournament.Command = ViewModel.OpenTournamentCommand;
		BtnPlayer.Command = ViewModel.OpenPlayerCommand;
	}
}
