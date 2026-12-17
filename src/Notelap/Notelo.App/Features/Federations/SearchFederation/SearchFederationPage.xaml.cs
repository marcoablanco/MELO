namespace Notelo.App.Features.Federations.SearchFederation;

using Notelo.Logic.Services.Analytics;

public partial class SearchFederationPage
{
	private readonly IAnalyticsService analyticsService;

	public SearchFederationPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);
		disposables.Add(this.Bind(ViewModel, vm => vm.SelectedIndex, page => page.PckFederations.SelectedIndex));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.FederationNames)
								 .Subscribe(names => PckFederations.ItemsSource = names, analyticsService.SendError));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CreateFederationCommand, page => page.BtnCreate.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.EditCommand, page => page.BtnEdit.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.DeleteCommand, page => page.BtnDelete.Command));
	}
}
