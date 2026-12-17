namespace Notelo.App.Features.Settings;

public partial class SettingsPage
{
	public SettingsPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);
		disposables.Add(this.Bind(ViewModel, vm => vm.AnalyticsConsent, page => page.SwtAnalyticsConsent.IsToggled));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SaveCommand, page => page.BtnSave.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ManageFederationsCommand, page => page.BtnFederations.Command));
	}
}
