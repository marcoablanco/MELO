namespace Notelo.App.Features.Federations.EditFederation;

public partial class EditFederationPage
{
	public EditFederationPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);
		disposables.Add(this.Bind(ViewModel, vm => vm.Name, page => page.TxtName.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SaveCommand, page => page.BtnSave.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CancelCommand, page => page.BtnCancel.Command));
		SetValidationControls(TxtName);
	}
}
