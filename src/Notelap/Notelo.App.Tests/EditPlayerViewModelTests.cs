namespace Notelo.App.Tests;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Notelo.App.Bases;
using Notelo.App.Features.Players.EditPlayer;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Players;
using NSubstitute;
using Xunit;

public class EditPlayerViewModelTests
{
	[Fact]
	public async Task CreateRemovesEditorBeforeOpeningPlayer()
	{
		var fixture = new Fixture();
		await fixture.ViewModel.OnAppearingAsync();

		await fixture.SaveAsync();

		Received.InOrder(() =>
		{
			fixture.Navigation.GoBackAsync();
			fixture.Navigation.GoToPlayerDetailAsync(7);
		});
	}

	[Fact]
	public async Task CreatingPlayerForTournamentRemovesEditorBeforeParticipation()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(null, true, 3);
		await fixture.ViewModel.OnAppearingAsync();

		await fixture.SaveAsync();

		Received.InOrder(() =>
		{
			fixture.Navigation.GoBackAsync();
			fixture.Navigation.GoToEditParticipationAsync(3, null, 7);
		});
	}

	[Fact]
	public async Task CreatingPlayerForPersonalGamePreservesInputsAndReturnsThroughSearch()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForPersonalGame(3, "Ana", FederationModel.FadaId, "123");
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Equal("Ana", fixture.ViewModel.Name);
		Assert.Equal("123", fixture.ViewModel.FadaIdentifier);

		await fixture.SaveAsync();

		Received.InOrder(() =>
		{
			fixture.Navigation.GoBackAsync();
			fixture.Navigation.GoToCreateOpponentFromPlayerAsync(3, 7);
		});
		await fixture.Players.Received().SaveAsync(Arg.Is<PlayerModel>(player =>
			player.Name == "Ana" && player.Identifiers.Any(item =>
				item.FederationId == FederationModel.FadaId && item.Identifier == "123")));
	}

	[Fact]
	public async Task EditingPlayerReturnsToExistingDetail()
	{
		var fixture = new Fixture();
		fixture.Players.GetAsync(7).Returns(new PlayerModel { Id = 7, Name = "Ana" });
		fixture.ViewModel.SetData(7, false, null);
		await fixture.ViewModel.OnAppearingAsync();

		await fixture.SaveAsync();

		await fixture.Navigation.Received(1).GoBackAsync();
		await fixture.Navigation.DidNotReceive().GoToPlayerDetailAsync(Arg.Any<uint>());
	}

	[Fact]
	public async Task NavigationFailureAfterSaveIsReportedSeparately()
	{
		var fixture = new Fixture();
		fixture.Navigation.GoBackAsync().Returns(Task.FromException(new InvalidOperationException()));
		await fixture.ViewModel.OnAppearingAsync();

		await fixture.SaveAsync();

		await fixture.Alerts.Received(1).ShowToastAsync(Notelo.App.Features.Players.Strings.Text.SavedNavigationError);
		await fixture.Navigation.DidNotReceive().GoToPlayerDetailAsync(Arg.Any<uint>());
	}

	[Fact]
	public async Task RetryingAfterNavigationFailureUpdatesSavedPlayer()
	{
		var fixture = new Fixture();
		fixture.Navigation.GoBackAsync().Returns(Task.FromException(new InvalidOperationException()));
		await fixture.ViewModel.OnAppearingAsync();

		await fixture.SaveAsync();
		await fixture.SaveAsync();

		Assert.Equal(new uint[] { 0, 7 }, fixture.SavedPlayerIds);
	}

	[Fact]
	public async Task CreateSavesOnlyNonEmptyFederationIdentifiers()
	{
		var fixture = new Fixture();
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Equal(string.Empty, fixture.ViewModel.FideIdentifier);
		Assert.Equal(string.Empty, fixture.ViewModel.FadaIdentifier);
		Assert.Equal(string.Empty, fixture.ViewModel.FegaxaIdentifier);
		fixture.ViewModel.Name = "Ana";
		fixture.ViewModel.FideIdentifier = "  123  ";
		fixture.ViewModel.FadaIdentifier = "  ";
		fixture.ViewModel.FegaxaIdentifier = "456";

		await fixture.SaveAsync();

		await fixture.Players.Received(1).FindByIdentifierAsync(1, "123");
		await fixture.Players.DidNotReceive().FindByIdentifierAsync(2, Arg.Any<string>());
		await fixture.Players.Received(1).FindByIdentifierAsync(3, "456");
		await fixture.Players.Received(1).SaveAsync(Arg.Is<PlayerModel>(player =>
			player.Identifiers.Count == 2 &&
			player.Identifiers.Any(item => item.FederationId == 1 && item.Identifier == "123") &&
			player.Identifiers.Any(item => item.FederationId == 3 && item.Identifier == "456")));
	}

	[Fact]
	public async Task EditLoadsAndSavesChangesAndRemovedIdentifiers()
	{
		var fixture = new Fixture();
		fixture.Players.GetAsync(7).Returns(new PlayerModel
		{
			Id = 7,
			Name = "Ana",
			Identifiers = new List<PlayerIdentifierModel>
			{
				new() { FederationId = 1, Identifier = "old" },
				new() { FederationId = 2, Identifier = "keep" }
			}
		});
		fixture.ViewModel.SetData(7, false, null);
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Equal("old", fixture.ViewModel.FideIdentifier);
		Assert.Equal("keep", fixture.ViewModel.FadaIdentifier);
		fixture.ViewModel.FideIdentifier = "";
		fixture.ViewModel.FadaIdentifier = "updated";

		await fixture.SaveAsync();

		await fixture.Players.Received(1).SaveAsync(Arg.Is<PlayerModel>(player =>
			player.Id == 7 && player.Identifiers.Count == 1 &&
			player.Identifiers[0].FederationId == 2 && player.Identifiers[0].Identifier == "updated"));
	}

	[Fact]
	public async Task DecliningDuplicatePreventsSaving()
	{
		var fixture = new Fixture();
		fixture.Players.FindByIdentifierAsync(1, "123").Returns(new List<PlayerModel> { new() { Id = 9 } });
		fixture.Alerts.ShowConfirmationAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
			.Returns(false);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.FideIdentifier = "123";

		await fixture.SaveAsync();

		await fixture.Players.DidNotReceive().SaveAsync(Arg.Any<PlayerModel>());
	}

	[Fact]
	public async Task LoadFailurePreventsSaving()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(7, false, null);
		fixture.Players.GetAsync(7).Returns(Task.FromException<PlayerModel>(new InvalidOperationException()));
		await fixture.ViewModel.OnAppearingAsync();

		await fixture.SaveAsync();

		await fixture.Players.DidNotReceive().SaveAsync(Arg.Any<PlayerModel>());
	}

	[Fact]
	public async Task UnknownFederationIdentifierIsPreserved()
	{
		var fixture = new Fixture();
		fixture.Players.GetAsync(7).Returns(new PlayerModel
		{
			Id = 7,
			Identifiers = new List<PlayerIdentifierModel> { new() { FederationId = 99, Identifier = "saved" } }
		});
		fixture.ViewModel.SetData(7, false, null);
		await fixture.ViewModel.OnAppearingAsync();

		await fixture.SaveAsync();

		await fixture.Players.Received(1).SaveAsync(Arg.Is<PlayerModel>(player =>
			player.Identifiers.Count == 1 && player.Identifiers[0].FederationId == 99 &&
			player.Identifiers[0].Identifier == "saved"));
	}

	private sealed class Fixture
	{
		public Fixture()
		{
			Players = Substitute.For<IPlayersService>();
			Alerts = Substitute.For<IAlertService>();
			Navigation = Substitute.For<INavigationService>();
			Players.FindByIdentifierAsync(Arg.Any<uint>(), Arg.Any<string>()).Returns(new List<PlayerModel>());
			Players.SaveAsync(Arg.Any<PlayerModel>()).Returns(call =>
			{
				SavedPlayerIds.Add(call.Arg<PlayerModel>().Id);
				return 7u;
			});
			var services = new ServiceCollection()
				.AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
				.AddSingleton<IAnalyticsService>(Substitute.For<IAnalyticsService>())
				.AddSingleton(Navigation)
				.AddSingleton(Alerts)
				.AddSingleton(Players)
				.BuildServiceProvider();
			ViewModel = new EditPlayerViewModel(services);
		}

		public IPlayersService Players { get; }
		public List<uint> SavedPlayerIds { get; } = new();
		public IAlertService Alerts { get; }
		public INavigationService Navigation { get; }
		public EditPlayerViewModel ViewModel { get; }

		public async Task SaveAsync()
		{
			var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			using var subscription = ViewModel.SaveCommand.Execute().Subscribe(_ => { }, completion.SetException, completion.SetResult);
			await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		}
	}
}
