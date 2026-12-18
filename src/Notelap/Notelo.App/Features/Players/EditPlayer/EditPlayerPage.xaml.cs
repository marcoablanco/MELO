namespace Notelo.App.Features.Players.EditPlayer;

using Notelo.Logic.Services.Analytics;

public partial class EditPlayerPage
{
	private readonly IAnalyticsService analyticsService;

	public EditPlayerPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
		SetValidationControls(TxtName, TxtBirthYear, TxtFideKFactor);
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.Bind(ViewModel, vm => vm.Name, page => page.TxtName.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.BirthYearText, page => page.TxtBirthYear.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.Gender, page => page.TxtGender.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.Club, page => page.TxtClub.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FideKFactorText, page => page.TxtFideKFactor.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FideIdentifier, page => page.TxtFideIdentifier.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FadaIdentifier, page => page.TxtFadaIdentifier.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FegaxaIdentifier, page => page.TxtFegaxaIdentifier.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SaveCommand, page => page.BtnSave.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CancelCommand, page => page.BtnCancel.Command));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.ForTournament)
								 .Subscribe(forTournament => BtnParticipation.IsVisible = forTournament,
											analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.ForTournament)
								 .Subscribe(forTournament => BtnSave.IsVisible = !forTournament,
											analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsCreating)
								 .Subscribe(isCreating => Title = isCreating
									 ? Strings.Text.CreateTitle : Strings.Text.EditTitle,
											analyticsService.SendError));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SaveCommand, page => page.BtnParticipation.Command));
	}

}
