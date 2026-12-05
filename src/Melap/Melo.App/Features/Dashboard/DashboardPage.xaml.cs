namespace Melo.App.Features.Dashboard;

public partial class DashboardPage
{
	public DashboardPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await ViewModel.RunAsync(async () => LblProfile.Text = await ViewModel.GetActiveNameAsync());
	}

	private async void OnSearchClicked(object? sender, EventArgs e)
	{
		await ViewModel.RunAsync(ViewModel.OpenSearchAsync);
	}

	private async void OnProfilesClicked(object? sender, EventArgs e)
	{
		await ViewModel.RunAsync(ViewModel.OpenProfilesAsync);
	}

	private async void OnSettingsClicked(object? sender, EventArgs e)
	{
		await ViewModel.RunAsync(ViewModel.OpenSettingsAsync);
	}
}
