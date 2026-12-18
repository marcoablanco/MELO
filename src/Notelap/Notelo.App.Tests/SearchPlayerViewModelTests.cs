namespace Notelo.App.Tests;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Notelo.App.Bases;
using Notelo.App.Features.Players.SearchPlayer;
using Notelo.App.Features.Players.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Federations;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using Xunit;

public class SearchPlayerViewModelTests
{
	[Fact]
	public async Task SelectingTournamentParticipantReturnsItsIdentityToGame()
	{
		var fixture = new Fixture();
		uint selected = 0;
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(new List<PlayerModel> { new() { Id = 5, Name = "Ana" } });
		fixture.Participations.GetAllAsync(17).Returns(new List<ParticipationModel> { new() { Id = 23, PlayerId = 5 } });
		fixture.ViewModel.SetDataForGame(17, id => selected = id);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedPlayerIndex = 0;

		await fixture.ExecuteOpenAsync();

		Assert.Equal(23u, selected);
		await fixture.Navigation.Received(1).GoBackAsync();
		await fixture.Navigation.DidNotReceive().GoToCreateParticipationForGameAsync(
			Arg.Any<uint>(), Arg.Any<uint>(), Arg.Any<Action<uint>>(), Arg.Any<bool>());
	}

	[Fact]
	public async Task SelectingPlayerOutsideTournamentOpensParticipationEditor()
	{
		var fixture = new Fixture();
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(new List<PlayerModel> { new() { Id = 5, Name = "Ana" } });
		fixture.Participations.GetAllAsync(17).Returns(new List<ParticipationModel>());
		fixture.ViewModel.SetDataForGame(17, _ => { });
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedPlayerIndex = 0;

		await fixture.ExecuteOpenAsync();

		await fixture.Navigation.Received(1).GoToCreateParticipationForGameAsync(17, 5, Arg.Any<Action<uint>>(), true);
	}

	[Fact]
	public async Task SelectingSavedOpponentReturnsThroughPersonalGameEditor()
	{
		var fixture = new Fixture();
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(new List<PlayerModel> { new() { Id = 5, Name = "Ana" } });
		fixture.ViewModel.SetData(true, 17, null, true);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedPlayerIndex = 0;

		await fixture.ExecuteOpenAsync();

		Assert.True(fixture.ViewModel.CanCreatePlayer);
		await fixture.Navigation.Received(1).GoToCreateOpponentFromPlayerAsync(17, 5);
	}

	[Fact]
	public async Task CreatingOpponentFromSearchPreservesSearchData()
	{
		var fixture = new Fixture();
		fixture.Federations.GetAllAsync().Returns(new List<FederationModel> { new(2, "FADA") });
		fixture.ViewModel.SetData(true, 17, null, true);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SearchText = "Ana";
		fixture.ViewModel.IdentifierText = "123";
		fixture.ViewModel.SelectedFederationIndex = 1;

		await fixture.ExecuteCreateAsync();

		await fixture.Navigation.Received(1).GoToCreatePlayerForPersonalGameAsync(17, "Ana", 2, "123");
	}

	[Fact]
	public async Task SelectingPlayerForAnonymousParticipationOpensLinkEditor()
	{
		var fixture = new Fixture();
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(new List<PlayerModel>
															   {
																   new() { Id = 5, Name = "Ana" }
															   });
		fixture.ViewModel.SetData(true, 17, 29);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedPlayerIndex = 0;

		await fixture.ExecuteOpenAsync();

		Assert.False(fixture.ViewModel.CanCreatePlayer);
		await fixture.Navigation.Received(1).GoToEditParticipationAsync(17, 29, 5);
	}

	[Fact]
	public async Task ReturningRefreshesResultsAndClearsPreviousSelection()
	{
		var fixture = new Fixture();
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(
			new List<PlayerModel> { new() { Id = 5, Name = "Ana" } },
			new List<PlayerModel> { new() { Id = 5, Name = "Ana updated" }, new() { Id = 6, Name = "Ana new" } });
		fixture.ViewModel.SearchText = "Ana";
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedPlayerIndex = 0;
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Equal(new[] { "Ana updated", "Ana new" }, fixture.ViewModel.PlayerNames);
		Assert.Equal(-1, fixture.ViewModel.SelectedPlayerIndex);
		await fixture.Players.Received(2).SearchAsync("Ana");
	}

	[Fact]
	public async Task ReturningKeepsFederationFilterWhenOrderChanges()
	{
		var fixture = new Fixture();
		fixture.Federations.GetAllAsync().Returns(
			new List<FederationModel> { new(1, "FIDE"), new(2, "FADA") },
			new List<FederationModel> { new(2, "FADA"), new(1, "FIDE") });
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(new List<PlayerModel>());
		fixture.Players.FindByIdentifierAsync(2, "123").Returns(new List<PlayerModel> { new() { Id = 5, Name = "Ana" } });
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedFederationIndex = 2;
		fixture.ViewModel.IdentifierText = "123";
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Equal(1, fixture.ViewModel.SelectedFederationIndex);
		Assert.Equal(new[] { "Ana" }, fixture.ViewModel.PlayerNames);
		await fixture.Players.Received(1).FindByIdentifierAsync(2, "123");
	}

	[Fact]
	public async Task ReturningAfterDeletionClearsResultsWithoutNoResultsToast()
	{
		var fixture = new Fixture();
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(
			new List<PlayerModel> { new() { Id = 5, Name = "Ana" } },
			new List<PlayerModel>());
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedPlayerIndex = 0;

		await fixture.ViewModel.OnAppearingAsync();

		Assert.Empty(fixture.ViewModel.PlayerNames);
		Assert.Equal(-1, fixture.ViewModel.SelectedPlayerIndex);
		await fixture.Alerts.DidNotReceive().ShowToastAsync(Text.NoResults);
	}

	[Fact]
	public async Task RefreshFailureClearsStaleResultsAndReportsError()
	{
		var fixture = new Fixture();
		var exception = new InvalidOperationException("Search failed");
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(
			Task.FromResult(new List<PlayerModel> { new() { Id = 5, Name = "Ana" } }),
			Task.FromException<List<PlayerModel>>(exception));
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedPlayerIndex = 0;

		await fixture.ViewModel.OnAppearingAsync();

		Assert.Empty(fixture.ViewModel.PlayerNames);
		Assert.Equal(-1, fixture.ViewModel.SelectedPlayerIndex);
		fixture.Analytics.Received(1).SendError(exception);
		await fixture.Alerts.Received(1).ShowToastAsync(Text.LoadError);
	}

	[Fact]
	public async Task ReturningWithRemovedFederationClearsResultsAndRequiresFederation()
	{
		var fixture = new Fixture();
		fixture.Federations.GetAllAsync().Returns(
			new List<FederationModel> { new(2, "FADA") },
			new List<FederationModel>());
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(new List<PlayerModel> { new() { Id = 5, Name = "Ana" } });
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedFederationIndex = 1;
		fixture.ViewModel.IdentifierText = "123";

		await fixture.ViewModel.OnAppearingAsync();

		Assert.Empty(fixture.ViewModel.PlayerNames);
		Assert.Equal(0, fixture.ViewModel.SelectedFederationIndex);
		await fixture.Alerts.Received(1).ShowToastAsync(Text.FederationRequired);
	}

	[Fact]
	public async Task ExplicitSearchWithNoMatchesShowsNoResults()
	{
		var fixture = new Fixture();
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(new List<PlayerModel>());
		await fixture.ViewModel.OnAppearingAsync();

		await fixture.ExecuteSearchAsync();

		await fixture.Alerts.Received(1).ShowToastAsync(Text.NoResults);
	}

	[Fact]
	public async Task FederationLoadFailureClearsResultsAndReportsError()
	{
		var fixture = new Fixture();
		var exception = new InvalidOperationException("Federations failed");
		fixture.Federations.GetAllAsync().Returns(
			Task.FromResult(new List<FederationModel>()),
			Task.FromException<List<FederationModel>>(exception));
		fixture.Players.SearchAsync(Arg.Any<string>()).Returns(new List<PlayerModel> { new() { Id = 5, Name = "Ana" } });
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SelectedPlayerIndex = 0;

		await fixture.ViewModel.OnAppearingAsync();

		Assert.Empty(fixture.ViewModel.PlayerNames);
		Assert.Equal(-1, fixture.ViewModel.SelectedPlayerIndex);
		fixture.Analytics.Received(1).SendError(exception);
		await fixture.Alerts.Received(1).ShowToastAsync(Text.LoadError);
	}

	private sealed class Fixture
	{
		public Fixture()
		{
			Players = Substitute.For<IPlayersService>();
			Federations = Substitute.For<IFederationsService>();
			Federations.GetAllAsync().Returns(new List<FederationModel>());
			Navigation = Substitute.For<INavigationService>();
			Alerts = Substitute.For<IAlertService>();
			Analytics = Substitute.For<IAnalyticsService>();
			Participations = Substitute.For<ITournamentParticipationsService>();
			var services = new ServiceCollection()
						   .AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
						   .AddSingleton(Players)
						   .AddSingleton(Federations)
						   .AddSingleton(Navigation)
						   .AddSingleton(Alerts)
						   .AddSingleton(Analytics)
						   .AddSingleton(Participations)
						   .BuildServiceProvider();
			ViewModel = new SearchPlayerViewModel(services);
		}

		public IPlayersService Players { get; }
		public IFederationsService Federations { get; }
		public INavigationService Navigation { get; }
		public IAlertService Alerts { get; }
		public IAnalyticsService Analytics { get; }
		public ITournamentParticipationsService Participations { get; }
		public SearchPlayerViewModel ViewModel { get; }

		public async Task ExecuteOpenAsync()
		{
			var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			using var subscription = ViewModel.OpenCommand.Execute()
											  .Subscribe(_ => { }, completion.SetException, completion.SetResult);
			await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		}

		public async Task ExecuteSearchAsync()
		{
			var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			using var subscription = ViewModel.SearchCommand.Execute()
											  .Subscribe(_ => { }, completion.SetException, completion.SetResult);
			await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		}

		public async Task ExecuteCreateAsync()
		{
			var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			using var subscription = ViewModel.CreatePlayerCommand.Execute()
				.Subscribe(_ => { }, completion.SetException, completion.SetResult);
			await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		}
	}
}