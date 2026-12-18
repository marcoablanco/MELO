namespace Notelo.App.Tests;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.EditParticipation;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using Xunit;

public class EditParticipationViewModelTests
{
	[Fact]
	public async Task SavingPlayerForGameReturnsSavedParticipationToCaller()
	{
		var fixture = new Fixture(null, 7);
		uint selected = 0;
		fixture.ViewModel.SetData(3, null, 7, true, true, id => selected = id);

		await fixture.SaveAsync();

		Assert.Equal(11u, selected);
		await fixture.Navigation.Received(2).GoBackAsync();
	}

	[Theory]
	[InlineData(false, 1)]
	[InlineData(true, 2)]
	public async Task CreatingOpponentReturnsToPersonalGame(bool fromSearch, int backCount)
	{
		var fixture = new Fixture(null, fromSearch ? 7u : null);
		fixture.ViewModel.SetData(3, null, fromSearch ? 7u : null, true, fromSearch);

		await fixture.SaveAsync();

		await fixture.Navigation.Received(backCount).GoBackAsync();
		await fixture.Navigation.DidNotReceive().GoToParticipationDetailAsync(Arg.Any<uint>(), Arg.Any<uint>());
	}

	[Fact]
	public async Task CreatingParticipationRemovesEditorBeforeOpeningDetail()
	{
		var fixture = new Fixture(null, null);
		await fixture.SaveAsync();

		Received.InOrder(() =>
		{
			fixture.Navigation.GoBackAsync();
			fixture.Navigation.GoToParticipationDetailAsync(3, 11);
		});
	}

	[Fact]
	public async Task EditingParticipationReturnsToExistingDetail()
	{
		var fixture = new Fixture(11, null);
		await fixture.SaveAsync();

		await fixture.Navigation.Received(1).GoBackAsync();
		await fixture.Navigation.DidNotReceive().GoToParticipationDetailAsync(Arg.Any<uint>(), Arg.Any<uint>());
	}

	[Fact]
	public async Task LinkingPlayerReturnsPastSearchToExistingDetail()
	{
		var fixture = new Fixture(11, 7);
		await fixture.SaveAsync();

		await fixture.Navigation.Received(2).GoBackAsync();
		await fixture.Navigation.DidNotReceive().GoToParticipationDetailAsync(Arg.Any<uint>(), Arg.Any<uint>());
	}

	[Fact]
	public async Task NavigationFailureAfterSaveIsReportedSeparately()
	{
		var fixture = new Fixture(null, null);
		fixture.Navigation.GoBackAsync().Returns(Task.FromException(new InvalidOperationException()));
		await fixture.SaveAsync();

		await fixture.Alerts.Received(1).ShowToastAsync(Text.ParticipationSavedNavigationError);
		await fixture.Navigation.DidNotReceive().GoToParticipationDetailAsync(Arg.Any<uint>(), Arg.Any<uint>());
	}

	[Fact]
	public async Task RetryingAfterNavigationFailureUpdatesSavedParticipation()
	{
		var fixture = new Fixture(null, null);
		fixture.Navigation.GoBackAsync().Returns(Task.FromException(new InvalidOperationException()));
		await fixture.ViewModel.OnAppearingAsync();

		await fixture.ExecuteSaveAsync();
		Assert.Equal(11u, fixture.SavedParticipation!.Id);
		await fixture.ExecuteSaveAsync();

		await fixture.Participations.Received(2).SaveAsync(Arg.Any<ParticipationModel>());
	}

	[Fact]
	public async Task InactiveSystemsCanBePreparedBeforeActivation()
	{
		var fixture = new Fixture(11, null);
		await fixture.ViewModel.OnAppearingAsync();
		Assert.True(fixture.ViewModel.IsFideRatingVisible);
		Assert.True(fixture.ViewModel.IsFadaRatingVisible);
		fixture.ViewModel.FideRatingText = "1500";
		fixture.ViewModel.FideKFactorText = "20";
		fixture.ViewModel.FadaRatingText = "1400";
		fixture.ViewModel.FadaKFactorText = "30";
		await fixture.ExecuteSaveAsync();
		Assert.Equal(1500, fixture.SavedParticipation!.FideRating);
		Assert.Equal(1400, fixture.SavedParticipation.FadaRating);
		Assert.Equal(20, fixture.SavedParticipation.FideKFactor);
		Assert.Equal(30, fixture.SavedParticipation.FadaKFactor);
	}

	private sealed class Fixture
	{
		public Fixture(uint? participationId, uint? playerId)
		{
			var tournamentsService = Substitute.For<ITournamentsService>();
			Participations = Substitute.For<ITournamentParticipationsService>();
			var playersService = Substitute.For<IPlayersService>();
			Navigation = Substitute.For<INavigationService>();
			Alerts = Substitute.For<IAlertService>();
			tournamentsService.GetAsync(3).Returns(new TournamentModel { Id = 3 });
			Participations.GetAsync(3, participationId, playerId)
				.Returns(new ParticipationModel { Id = participationId ?? 0, TournamentId = 3, PlayerName = "Ana" });
			Participations.SaveAsync(Arg.Any<ParticipationModel>()).Returns(call =>
			{
				SavedParticipation = call.Arg<ParticipationModel>();
				return 11u;
			});
			playersService.GetAsync(Arg.Any<uint>()).Returns(new PlayerModel { Id = 7, Name = "Ana" });
			var services = new ServiceCollection()
				.AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
				.AddSingleton(Substitute.For<IAnalyticsService>())
				.AddSingleton(tournamentsService)
				.AddSingleton(Participations)
				.AddSingleton(playersService)
				.AddSingleton(Navigation)
				.AddSingleton(Alerts)
				.BuildServiceProvider();
			ViewModel = new EditParticipationViewModel(services);
			ViewModel.SetData(3, participationId, playerId);
		}

		public INavigationService Navigation { get; }
		public ITournamentParticipationsService Participations { get; }
		public ParticipationModel? SavedParticipation { get; private set; }
		public IAlertService Alerts { get; }
		public EditParticipationViewModel ViewModel { get; }

		public async Task SaveAsync()
		{
			await ViewModel.OnAppearingAsync();
			await ExecuteSaveAsync();
		}

		public async Task ExecuteSaveAsync()
		{
			var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			using var subscription = ViewModel.SaveCommand.Execute().Subscribe(_ => { }, completion.SetException, completion.SetResult);
			await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		}
	}
}
