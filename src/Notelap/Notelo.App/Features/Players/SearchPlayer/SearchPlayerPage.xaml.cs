namespace Notelo.App.Features.Players.SearchPlayer;

using Notelo.Logic.Services.Analytics;

public partial class SearchPlayerPage
{
	private readonly IAnalyticsService analyticsService;

	public SearchPlayerPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.Bind(ViewModel, vm => vm.SearchText, page => page.TxtSearch.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.IdentifierText, page => page.TxtIdentifier.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.SelectedFederationIndex, page => page.PckFederation.SelectedIndex));
		disposables.Add(this.Bind(ViewModel, vm => vm.SelectedPlayerIndex, page => page.PckPlayers.SelectedIndex));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.FederationNames, page => page.PckFederation.ItemsSource));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.PlayerNames, page => page.PckPlayers.ItemsSource));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.DuplicateWarning, page => page.LblDuplicateWarning.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SearchCommand, page => page.BtnSearch.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.OpenCommand, page => page.BtnOpen.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.OpenCommand, page => page.BtnSelect.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.OpenCommand, page => page.BtnLink.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CreatePlayerCommand, page => page.BtnCreate.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CanCreatePlayer, page => page.BtnCreate.IsVisible));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.ForTournament)
								 .Subscribe(forTournament =>
								 {
									 BtnOpen.IsVisible = !forTournament;
									 BtnSelect.IsVisible = forTournament;
								 }, analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.ParticipationId)
								 .Subscribe(participationId =>
								 {
									 BtnSelect.IsVisible = ViewModel.ForTournament && !participationId.HasValue;
									 BtnLink.IsVisible = ViewModel.ForTournament && participationId.HasValue;
								 }, analyticsService.SendError));
	}
}