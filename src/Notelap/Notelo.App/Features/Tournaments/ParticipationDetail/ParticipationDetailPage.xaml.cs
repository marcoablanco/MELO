namespace Notelo.App.Features.Tournaments.ParticipationDetail;

using Notelo.Logic.Services.Analytics;

public partial class ParticipationDetailPage
{
	private readonly IAnalyticsService analyticsService;

	public ParticipationDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.OneWayBind(ViewModel, vm => vm.Name, page => page.LblName.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.Details, page => page.LblDetails.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.EditCommand, page => page.BtnEdit.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.LinkPlayerCommand,
			page => page.BtnLinkPlayer.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.MakeAnonymousCommand,
			page => page.BtnMakeAnonymous.Command));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsLinked)
								 .Subscribe(isLinked =>
								 {
									 BtnLinkPlayer.IsVisible = !isLinked;
									 BtnMakeAnonymous.IsVisible = isLinked;
								 }, analyticsService.SendError));
	}
}
