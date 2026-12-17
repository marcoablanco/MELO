namespace Notelo.App.Features.Players.PlayerDetail;

public partial class PlayerDetailPage
{
	public PlayerDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.OneWayBind(ViewModel, vm => vm.Name, page => page.LblName.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.Details, page => page.LblDetails.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.RatingHistory, page => page.LblRatingHistory.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.FavoriteButtonText, page => page.BtnFavorite.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.EditCommand, page => page.BtnEdit.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.FavoriteCommand, page => page.BtnFavorite.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.DeleteCommand, page => page.BtnDelete.Command));
		disposables.Add(this.Bind(ViewModel, vm => vm.SelectedTournamentIndex,
			page => page.PckTournaments.SelectedIndex));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.TournamentNames,
			page => page.PckTournaments.ItemsSource));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.OpenTournamentCommand,
			page => page.BtnOpenTournament.Command));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.TournamentNames)
								 .Subscribe(names =>
								 {
									 LblNoTournaments.IsVisible = names.Count == 0;
									 PckTournaments.IsVisible = names.Count > 0;
									 BtnOpenTournament.IsVisible = names.Count > 0;
								 }));
	}
}
