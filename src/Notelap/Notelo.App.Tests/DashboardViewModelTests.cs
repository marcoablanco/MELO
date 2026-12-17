namespace Notelo.App.Tests;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Notelo.App.Bases;
using Notelo.App.Features.Dashboard;
using Notelo.App.Features.Dashboard.Strings;
using Notelo.App.Models;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using Xunit;

public class DashboardViewModelTests
{
	[Fact]
	public void TournamentCellModelKeepsTournamentAndOpenCommand()
	{
		var fixture = new Fixture();
		var tournament = new ResumeTournamentModel(7, "Open", new DateOnly(2026, 12, 15));

		var model = ResumeTournamentUIModel.From(tournament, fixture.ViewModel.OpenTournamentCommand);

		Assert.Same(tournament, model.Model);
		Assert.Same(fixture.ViewModel.OpenTournamentCommand, model.Command);
	}

	[Fact]
	public async Task AppearingLoadsAndRefreshesTournaments()
	{
		var fixture = new Fixture();
		fixture.Tournaments.GetResumesAsync().Returns(
			new List<ResumeTournamentModel> { new(7, "Open", new DateOnly(2026, 12, 15)) },
			new List<ResumeTournamentModel>());

		await fixture.ViewModel.OnAppearingAsync();
		var item = Assert.Single(fixture.ViewModel.Tournaments);
		Assert.Equal(7u, item.Model.Id);
		Assert.Equal("Open", item.Model.Name);
		Assert.Equal(new DateOnly(2026, 12, 15), item.Model.StartDate);
		Assert.Same(fixture.ViewModel.OpenTournamentCommand, item.Command);

		await fixture.ViewModel.OnAppearingAsync();
		Assert.Empty(fixture.ViewModel.Tournaments);
	}

	[Fact]
	public async Task AppearingLoadsFavoritePlayers()
	{
		var fixture = new Fixture();
		fixture.Players.SearchAsync(null).Returns(new List<PlayerModel>
		{
			new() { Id = 3, Name = "Ana", IsFavorite = true },
			new() { Id = 4, Name = "Luis", IsFavorite = false }
		});

		await fixture.ViewModel.OnAppearingAsync();

		var favorite = Assert.Single(fixture.ViewModel.FavoritePlayers);
		Assert.Equal(3u, favorite.Id);
		Assert.Equal(new[] { "Ana" }, fixture.ViewModel.FavoritePlayerNames);
	}

	[Fact]
	public async Task OpeningFavoriteUsesItsPlayerIdentifier()
	{
		var fixture = new Fixture();
		fixture.Players.SearchAsync(null).Returns(new List<PlayerModel>
		{
			new() { Id = 3, Name = "Ana", IsFavorite = true }
		});
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedFavoriteIndex = 0;

		await fixture.ExecuteAsync(fixture.ViewModel.OpenFavoriteCommand);

		await fixture.Navigation.Received(1).GoToPlayerDetailAsync(3);
	}

	[Fact]
	public async Task LoadFailureIsReportedAndReloadsOnNextAppearance()
	{
		var fixture = new Fixture();
		fixture.Tournaments.GetResumesAsync().Returns(
			_ => Task.FromException<List<ResumeTournamentModel>>(new InvalidOperationException()),
			_ => Task.FromResult(new List<ResumeTournamentModel> { new(7, "Open", new DateOnly(2026, 12, 15)) }));

		await fixture.ViewModel.OnAppearingAsync();
		fixture.Analytics.Received(1).SendError(Arg.Any<Exception>());
		await fixture.Alerts.Received(1).ShowToastAsync(Text.LoadError);

		await fixture.ViewModel.OnAppearingAsync();
		Assert.Single(fixture.ViewModel.Tournaments);
	}

	[Fact]
	public async Task OpeningTournamentUsesItsIdentifier()
	{
		var fixture = new Fixture();
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var subscription = fixture.ViewModel.OpenTournamentCommand.Execute(7).Subscribe(_ => { }, completion.SetException, completion.SetResult);
		await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		await fixture.Navigation.Received(1).GoToTournamentDetailAsync(7);
	}

	[Fact]
	public async Task OpenFailureIsReported()
	{
		var fixture = new Fixture();
		fixture.Navigation.GoToTournamentDetailAsync(7).Returns(Task.FromException(new InvalidOperationException()));
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var subscription = fixture.ViewModel.OpenTournamentCommand.Execute(7).Subscribe(_ => { }, completion.SetException, completion.SetResult);
		await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		fixture.Analytics.Received(1).SendError(Arg.Any<Exception>());
		await fixture.Alerts.Received(1).ShowToastAsync(Text.OpenError);
	}

	[Fact]
	public async Task SettingsCommandOpensSettings()
	{
		var fixture = new Fixture();
		await fixture.ExecuteAsync(fixture.ViewModel.SettingsCommand);
		await fixture.Navigation.Received(1).GoToSettingsAsync();
	}

	private sealed class Fixture
	{
		public Fixture()
		{
			Tournaments = Substitute.For<ITournamentsService>();
			Players = Substitute.For<IPlayersService>();
			Players.SearchAsync(null).Returns(new List<PlayerModel>());
			Navigation = Substitute.For<INavigationService>();
			Alerts = Substitute.For<IAlertService>();
			Analytics = Substitute.For<IAnalyticsService>();
			var services = new ServiceCollection()
				.AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
				.AddSingleton(Tournaments)
				.AddSingleton(Players)
				.AddSingleton(Navigation)
				.AddSingleton(Alerts)
				.AddSingleton(Analytics)
				.BuildServiceProvider();
			ViewModel = new DashboardViewModel(services);
		}

		public ITournamentsService Tournaments { get; }
		public IPlayersService Players { get; }
		public INavigationService Navigation { get; }
		public IAlertService Alerts { get; }
		public IAnalyticsService Analytics { get; }
		public DashboardViewModel ViewModel { get; }

		public async Task ExecuteAsync(ReactiveCommand<RxVoid, RxVoid> command)
		{
			var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			using var subscription = command.Execute().Subscribe(_ => { }, completion.SetException, completion.SetResult);
			await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		}
	}
}
