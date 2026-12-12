namespace Melo.App.Features.Tournaments.SearchTournament;

public partial class SearchTournamentPage
{
	public SearchTournamentPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnOpen.Command = ViewModel.OpenCommand;
	}
}
