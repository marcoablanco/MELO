namespace Melo.App.Features.Profiles.SelectActiveProfile;

using ReactiveUI;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Disposables;

public partial class SelectActiveProfilePage
{
	public SelectActiveProfilePage(IServiceProvider services) : base(services)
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
