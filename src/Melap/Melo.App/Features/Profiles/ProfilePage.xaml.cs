namespace Melo.App.Features.Profiles;

public partial class ProfilePage
{
	public ProfilePage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnCreate.Command = ViewModel.CreateCommand;
		BtnSelect.Command = ViewModel.SelectCommand;
		BtnEdit.Command = ViewModel.EditCommand;
	}
}
