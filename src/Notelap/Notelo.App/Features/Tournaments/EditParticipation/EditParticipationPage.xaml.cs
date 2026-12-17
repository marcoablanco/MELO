namespace Notelo.App.Features.Tournaments.EditParticipation;

using Notelo.Logic.Services.Analytics;

public partial class EditParticipationPage
{
	private readonly IAnalyticsService analyticsService;

	public EditParticipationPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
		SetValidationControls(TxtPlayerName, TxtFideRating, TxtFideKFactor, TxtFadaRating, TxtFadaKFactor);
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.Bind(ViewModel, vm => vm.PlayerName, page => page.TxtPlayerName.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.Club, page => page.TxtClub.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FideRatingText, page => page.TxtFideRating.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FideKFactorText, page => page.TxtFideKFactor.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FadaRatingText, page => page.TxtFadaRating.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FadaKFactorText, page => page.TxtFadaKFactor.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsPlayerNameEditable, page => page.TxtPlayerName.IsEnabled));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsFideRatingVisible, page => page.TxtFideRating.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsFideRatingVisible, page => page.TxtFideKFactor.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsFadaRatingVisible, page => page.TxtFadaRating.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsFadaRatingVisible, page => page.TxtFadaKFactor.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsNationalRatingUnavailable,
			page => page.LblNationalRatingUnavailable.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SaveCommand, page => page.BtnSave.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CancelCommand, page => page.BtnCancel.Command));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Title)
								 .Subscribe(title => Title = title, analyticsService.SendError));
	}
}
