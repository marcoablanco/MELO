namespace Melo.App.Features.Profiles.SelectActiveProfile;

public partial class SelectActiveProfilePage
{
	public SelectActiveProfilePage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Profiles)
								 .Subscribe(profiles => BindableLayout.SetItemsSource(StackProfiles, profiles)));
	}
}
