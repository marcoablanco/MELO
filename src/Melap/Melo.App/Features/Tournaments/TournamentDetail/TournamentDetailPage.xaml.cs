namespace Melo.App.Features.Tournaments.TournamentDetail;

public partial class TournamentDetailPage
{
	public TournamentDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	private async void OnPlayerClicked(object? sender, EventArgs e)
	{
		await ViewModel.RunAsync(ViewModel.OpenPlayerAsync);
	}

	private async void OnAssociateClicked(object? sender, EventArgs e)
	{
		await ViewModel.RunAsync(ViewModel.AssociateAsync);
	}
}
