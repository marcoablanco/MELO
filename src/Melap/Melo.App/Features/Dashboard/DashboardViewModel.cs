namespace Melo.App.Features.Dashboard;

using Melo.App.Bases;
using Melo.App.Services.Navigation;

public class DashboardViewModel : BaseViewModel
{
	public DashboardViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		var navigation = serviceProvider.GetRequiredService<INavigationService>();
		CreateTournamentCommand = CreateCommand(navigation.GoToEditTournamentAsync);
		OpenTournamentCommand = CreateCommand(navigation.GoToTournamentDetailAsync);
		SearchTournamentCommand = CreateCommand(navigation.GoToSearchTournamentAsync);
		SearchPlayerCommand = CreateCommand(navigation.GoToSearchPlayerAsync);
		CreatePlayerCommand = CreateCommand(navigation.GoToEditPlayerAsync);
		SettingsCommand = CreateCommand(navigation.GoToSettingsAsync);
	}

	public ReactiveCommand<RxVoid, RxVoid> CreateTournamentCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> OpenTournamentCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SearchTournamentCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SearchPlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CreatePlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SettingsCommand { get; }
}
