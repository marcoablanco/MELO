namespace Melo.App.Features.Settings;

public partial class SettingsPage
{
	public SettingsPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnAllow.Command = ViewModel.SetConsentCommand;
		BtnAllow.CommandParameter = true;
		BtnDecline.Command = ViewModel.SetConsentCommand;
		BtnDecline.CommandParameter = false;
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ConsentStatus, v => v.LblConsentStatus.Text));
	}
}
