namespace Notelo.App.Tests;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.Games;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using Xunit;

public class GamesViewModelTests
{
	[Theory]
	[InlineData(0, 1)]
	[InlineData(1, 0.5)]
	[InlineData(2, 0)]
	[InlineData(3, 0)]
	[InlineData(4, 0)]
	public async Task SoloTypeSuggestsEditablePoints(int typeIndex, double expected)
	{
		var fixture = new Fixture();
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SoloTypeIndex = typeIndex;
		Assert.Equal((decimal)expected, decimal.Parse(fixture.ViewModel.SoloPoints, CultureInfo.CurrentUICulture));
		fixture.ViewModel.SoloParticipantIndex = 0;
		fixture.ViewModel.SoloPoints = "1";
		fixture.RoundResultsWithoutOpponentService.SaveAsync(Arg.Any<RoundResultWithoutOpponentModel>()).Returns(43u);
		await ExecuteAsync(fixture.ViewModel.SaveSoloCommand);
		await fixture.RoundResultsWithoutOpponentService.Received().SaveAsync(Arg.Is<RoundResultWithoutOpponentModel>(result => result.Points == 1m));
	}

	[Fact]
	public async Task SelectingSoloResultPreservesStoredPointsAndResetRestoresSuggestion()
	{
		var fixture = new Fixture();
		fixture.RoundResultsWithoutOpponentService.GetAllAsync(7, 9).Returns(new List<RoundResultWithoutOpponentModel>
		{
			new() { Id = 43, ParticipationId = 11, Type = RoundResultWithoutOpponentTypeEnum.RequestedBye, Points = 0.75m }
		});
		await fixture.ViewModel.OnAppearingAsync();
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var subscription = fixture.ViewModel.SelectSoloCommand.Execute(43)
			.Subscribe(_ => { }, completion.SetException, completion.SetResult);
		await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		Assert.Equal(0.75m, decimal.Parse(fixture.ViewModel.SoloPoints, CultureInfo.CurrentUICulture));
		fixture.ViewModel.SoloTypeIndex = -1;
		fixture.ViewModel.SoloTypeIndex = 1;
		Assert.Equal(0.75m, decimal.Parse(fixture.ViewModel.SoloPoints, CultureInfo.CurrentUICulture));
		await ExecuteAsync(fixture.ViewModel.NewSoloCommand);
		Assert.Equal(1m, decimal.Parse(fixture.ViewModel.SoloPoints, CultureInfo.CurrentUICulture));
	}

	[Fact]
	public async Task SaveUsesSharedResultAndPreservesSavedIdForRetry()
	{
		var fixture = new Fixture();
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.FirstIndex = 0;
		fixture.ViewModel.SecondIndex = 1;
		fixture.ViewModel.OutcomeIndex = 1;
		fixture.ViewModel.PlayedIndex = 1;
		fixture.ViewModel.FideIndex = 2;
		fixture.GamesService.SaveAsync(Arg.Any<GameModel>()).Returns(42u);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.GamesService.Received(1).SaveAsync(Arg.Is<GameModel>(game =>
			game.Id == 0 && game.FirstParticipationId == 11 && game.SecondParticipationId == 12 &&
			game.Outcome == MatchOutcomeEnum.FirstWin && game.WasPlayed == true && game.CountsForFide == false &&
			game.CountsForFada == null));
		await fixture.GamesService.Received(1).SaveAsync(Arg.Is<GameModel>(game => game.Id == 42));
	}

	[Fact]
	public async Task SoloResultUsesExplicitPointsAndSavedIdentity()
	{
		var fixture = new Fixture();
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SoloParticipantIndex = 0;
		fixture.ViewModel.SoloTypeIndex = 1;
		fixture.ViewModel.SoloPoints = "1";
		fixture.ViewModel.SoloReason = "Requested";
		fixture.RoundResultsWithoutOpponentService.SaveAsync(Arg.Any<RoundResultWithoutOpponentModel>()).Returns(43u);
		await ExecuteAsync(fixture.ViewModel.SaveSoloCommand);
		await ExecuteAsync(fixture.ViewModel.SaveSoloCommand);
		await fixture.RoundResultsWithoutOpponentService.Received(1).SaveAsync(Arg.Is<RoundResultWithoutOpponentModel>(result =>
			result.Id == 0 && result.ParticipationId == 11 && result.Type == RoundResultWithoutOpponentTypeEnum.RequestedBye &&
			result.Points == 1 && result.Reason == "Requested"));
		await fixture.RoundResultsWithoutOpponentService.Received(1).SaveAsync(Arg.Is<RoundResultWithoutOpponentModel>(result => result.Id == 43));
	}

	[Fact]
	public async Task SelectingGameRestoresResultAndBothOverrides()
	{
		var fixture = new Fixture();
		fixture.GamesService.GetAllAsync(7, 9).Returns(new List<GameModel>
		{
			new()
			{
				Id = 42, TournamentId = 7, RoundId = 9, FirstParticipationId = 12, SecondParticipationId = 11,
				Outcome = MatchOutcomeEnum.BothLose, WasPlayed = false,
				FirstAbsent = true, SecondAbsent = true, CountsForFide = false, CountsForFada = true
			}
		});
		await fixture.ViewModel.OnAppearingAsync();
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var subscription = fixture.ViewModel.SelectCommand.Execute(42)
			.Subscribe(_ => { }, completion.SetException, completion.SetResult);
		await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		Assert.Equal(1, fixture.ViewModel.FirstIndex);
		Assert.Equal(0, fixture.ViewModel.SecondIndex);
		Assert.Equal(4, fixture.ViewModel.OutcomeIndex);
		Assert.Equal(2, fixture.ViewModel.PlayedIndex);
		Assert.True(fixture.ViewModel.FirstAbsent);
		Assert.True(fixture.ViewModel.SecondAbsent);
		Assert.Equal(2, fixture.ViewModel.FideIndex);
		Assert.Equal(1, fixture.ViewModel.FadaIndex);
	}

	[Fact]
	public async Task FailedLoadPreventsSaveAndCanBeRetried()
	{
		var fixture = new Fixture();
		fixture.GamesService.GetAllAsync(7, 9).Returns(
			Task.FromException<List<GameModel>>(new InvalidOperationException()),
			Task.FromResult(new List<GameModel>()));
		await fixture.ViewModel.OnAppearingAsync();
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.GamesService.DidNotReceive().SaveAsync(Arg.Any<GameModel>());
		await fixture.Alerts.Received().ShowToastAsync(Text.GamesLoadError);
		await ExecuteAsync(fixture.ViewModel.RetryCommand);
		Assert.True(fixture.ViewModel.IsLoaded);
	}

	[Fact]
	public async Task FailedReloadPreservesParticipantSelectionForRetry()
	{
		var fixture = new Fixture();
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.FirstIndex = 0;
		fixture.ViewModel.SecondIndex = 1;
		fixture.ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 12, PlayerName = "Second" },
			new() { Id = 11, PlayerName = "First" }
		});
		fixture.GamesService.GetAllAsync(7, 9).Returns(
			Task.FromException<List<GameModel>>(new InvalidOperationException()),
			Task.FromResult(new List<GameModel>()));
		await fixture.ViewModel.OnAppearingAsync();
		Assert.False(fixture.ViewModel.IsLoaded);
		await ExecuteAsync(fixture.ViewModel.RetryCommand);
		Assert.Equal(1, fixture.ViewModel.FirstIndex);
		Assert.Equal(0, fixture.ViewModel.SecondIndex);
	}

	private async Task ExecuteAsync(ReactiveCommand<RxVoid, RxVoid> command)
	{
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var subscription = command.Execute().Subscribe(_ => { }, completion.SetException, completion.SetResult);
		await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
	}

	private sealed class Fixture
	{
		public Fixture()
		{
			GamesService = Substitute.For<IGamesService>();
			ParticipationsService = Substitute.For<ITournamentParticipationsService>();
			RoundResultsWithoutOpponentService = Substitute.For<IRoundResultsWithoutOpponentService>();
			RoundResultsWithoutOpponentService.GetSuggestedPoints(Arg.Any<RoundResultWithoutOpponentTypeEnum>()).Returns(call =>
				call.Arg<RoundResultWithoutOpponentTypeEnum>() switch
				{
					RoundResultWithoutOpponentTypeEnum.AssignedBye => 1m,
					RoundResultWithoutOpponentTypeEnum.RequestedBye => 0.5m,
					_ => 0m
				});
			Alerts = Substitute.For<IAlertService>();
			GamesService.GetAllAsync(7, 9).Returns(new List<GameModel>());
			RoundResultsWithoutOpponentService.GetAllAsync(7, 9).Returns(new List<RoundResultWithoutOpponentModel>());
			ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
			{
				new() { Id = 11, PlayerName = "First" },
				new() { Id = 12, PlayerName = "Second" }
			});
			var services = new ServiceCollection()
				.AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
				.AddSingleton(Substitute.For<IAnalyticsService>())
				.AddSingleton(GamesService)
				.AddSingleton(ParticipationsService)
				.AddSingleton(RoundResultsWithoutOpponentService)
				.AddSingleton(Alerts)
				.AddSingleton(Substitute.For<INavigationService>())
				.BuildServiceProvider();
			ViewModel = new GamesViewModel(services);
			ViewModel.SetData(7, 9);
		}

		public IGamesService GamesService { get; }
		public ITournamentParticipationsService ParticipationsService { get; }
		public IRoundResultsWithoutOpponentService RoundResultsWithoutOpponentService { get; }
		public IAlertService Alerts { get; }
		public GamesViewModel ViewModel { get; }
	}
}
