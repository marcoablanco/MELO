namespace Melo.App.Features.Tournaments.TournamentSearch;

public partial class TournamentSearchPage
{
	public TournamentSearchPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	private void OnSearchClicked(object? sender, EventArgs e)
	{
		Results.IsVisible = true;
	}

	private async void OnTournamentClicked(object? sender, EventArgs e)
	{
		await ViewModel.RunAsync(ViewModel.OpenTournamentAsync);
	}

	private async void OnPlayerClicked(object? sender, EventArgs e)
	{
		await ViewModel.RunAsync(ViewModel.OpenPlayerAsync);
	}
}
