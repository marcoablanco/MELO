namespace Notelo.App.Features.Tournaments.SearchTournament;

using Notelo.Logic.Services.Analytics;
using ReactiveUI.Primitives.Signals;

public partial class SearchTournamentPage
{
	private readonly IAnalyticsService analyticsService;

	public SearchTournamentPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.Bind(ViewModel, vm => vm.SearchText, v => v.TxtSearch.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.SelectedIndex, v => v.PckTournaments.SelectedIndex));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Results).Subscribe(UpdateResults, analyticsService.SendError));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SearchCommand, v => v.BtnSearch.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.OpenCommand, v => v.BtnOpen.Command));
	}

	private void UpdateResults(List<string> results)
	{
		PckTournaments.ItemsSource = results;
	}
}
