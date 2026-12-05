namespace Melo.App.Features.Tournaments;

using Melo.App.Controls;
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
		disposables.Add(this.Bind(ViewModel, vm => vm.LastName, page => page.TxtLastName.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FirstName, page => page.TxtFirstName.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.IncludeUnassociated, page => page.SwitchIncludeUnassociated.IsToggled));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Results).Subscribe(ShowResults));
	}

	private void ShowResults(List<CachedPlayerTournamentModel> results)
	{
		StackResults.Children.Clear();
		LblNoResults.IsVisible = results.Count == 0;
		foreach (var result in results)
		{
			StackResults.Children.Add(new ButtonControl
			{
				Text = $"{result.TournamentName}\n{result.PlayerName}",
				Command = ViewModel.OpenCommand,
				CommandParameter = result
			});
		}
	}
}
