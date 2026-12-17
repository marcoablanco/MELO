namespace Notelo.App.Tests;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Notelo.App.Bases;
using Notelo.App.Features.Players.SearchPlayer;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Federations;
using Notelo.Logic.Services.Players;
using NSubstitute;
using Xunit;

public class SearchPlayerViewModelTests
{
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

	private sealed class Fixture
	{
		public Fixture()
		{
			Players = Substitute.For<IPlayersService>();
			Federations = Substitute.For<IFederationsService>();
			Federations.GetAllAsync().Returns(new List<FederationModel>());
			Navigation = Substitute.For<INavigationService>();
			var services = new ServiceCollection()
						   .AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
						   .AddSingleton(Players)
						   .AddSingleton(Federations)
						   .AddSingleton(Navigation)
						   .AddSingleton(Substitute.For<IAlertService>())
						   .AddSingleton(Substitute.For<IAnalyticsService>())
						   .BuildServiceProvider();
			ViewModel = new SearchPlayerViewModel(services);
		}

		public IPlayersService Players { get; }
		public IFederationsService Federations { get; }
		public INavigationService Navigation { get; }
		public SearchPlayerViewModel ViewModel { get; }

		public async Task ExecuteOpenAsync()
		{
			var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			using var subscription = ViewModel.OpenCommand.Execute()
											  .Subscribe(_ => { }, completion.SetException, completion.SetResult);
			await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		}
	}
}