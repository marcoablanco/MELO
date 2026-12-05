namespace Melo.App.Features.Profiles;

public partial class ProfilePage
{
	public ProfilePage(IServiceProvider services) : base(services)
	{
		InitializeComponent();
		BtnCreate.Command = ViewModel.CreateCommand;
		BtnSelect.Command = ViewModel.SelectCommand;
		BtnEdit.Command = ViewModel.EditCommand;
	}
}
