namespace Melo.App.Features.Tournaments;

using Melo.App.Features.Dashboard;
using Melo.Logic.Models;

public partial class TournamentSearchPage
{
	public TournamentSearchPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);
		BtnSearch.Command = ViewModel.SearchCommand;
		disposables.Add(this.Bind(ViewModel, vm => vm.Name, page => page.TxtName.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.IncludeUnassociated, page => page.SwitchIncludeUnassociated.IsToggled));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Results).Subscribe(ShowResults));
	}

	private void ShowResults(List<ResumePlayerTournamentModel> results)
	{
		LblNoResults.IsVisible = results.Count == 0;
		BindableLayout.SetItemsSource(StackResults,
			results.Select(result => ResumePlayerTournamentUIModel.From(result, ViewModel.OpenCommand)).ToList());
	}
}
