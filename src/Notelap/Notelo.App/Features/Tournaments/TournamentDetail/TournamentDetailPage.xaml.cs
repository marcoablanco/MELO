namespace Notelo.App.Features.Tournaments.TournamentDetail;

using Notelo.Logic.Services.Analytics;

public partial class TournamentDetailPage
{
	private readonly IAnalyticsService analyticsService;

	public TournamentDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.OneWayBind(ViewModel, vm => vm.Name, page => page.LblName.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.Details, page => page.LblDetails.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.SelectedParticipantIndex, page => page.PckParticipants.SelectedIndex));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ParticipantNames, page => page.PckParticipants.ItemsSource));
		disposables.Add(this.Bind(ViewModel, vm => vm.SelectedFavoriteIndex, page => page.PckFavoritePlayers.SelectedIndex));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.FavoritePlayerNames,
			page => page.PckFavoritePlayers.ItemsSource));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.EditCommand, page => page.BtnEdit.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.DeleteCommand, page => page.BtnDelete.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SearchPlayerCommand, page => page.BtnSearchPlayer.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.AddAnonymousCommand, page => page.BtnAddAnonymous.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.OpenParticipationCommand, page => page.BtnOpenParticipation.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.AddFavoriteCommand, page => page.BtnAddFavorite.Command));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.ParticipantNames)
								 .Subscribe(names => LblNoParticipants.IsVisible = names.Count == 0,
											analyticsService.SendError));
	}
}
