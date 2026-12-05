namespace Melo.App.Features.Profiles.ProfileDetail;

public partial class ProfileDetailPage
{
	public ProfileDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnSave.Command = ViewModel.SaveCommand;
		disposables.Add(this.Bind(ViewModel, vm => vm.Name, v => v.TxtName.Text));
	}
}
