namespace Notelo.App.Tests;

using System.Globalization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.ParticipationDetail;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using Xunit;

public class ParticipationDetailViewModelTests
{
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task ParticipationDetailsShowFideDataOnlyForFideTournaments(bool isFide)
	{
		var fixture = new Fixture();
		fixture.TournamentsService.GetAsync(7).Returns(new TournamentModel
		{
			Id = 7, IsFide = isFide, NationalFederationId = FederationModel.FadaId
		});
		fixture.ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "Player", FideRating = 1700, FadaRating = 1600 }
		});

		await fixture.ViewModel.OnAppearingAsync();

		Assert.True(fixture.ViewModel.IsLoaded, fixture.Error?.ToString());
		Assert.Contains("1600", fixture.ViewModel.Details);
		Assert.Equal(isFide, fixture.ViewModel.Details.Contains("FIDE", StringComparison.Ordinal));
		Assert.Equal(isFide, fixture.ViewModel.Details.Contains("1700", StringComparison.Ordinal));
	}

	[Fact]
	public async Task UnnamedOpponentIsDisplayedWithoutChangingItsName()
	{
		var fixture = new Fixture();
		var opponent = new ParticipationModel { Id = 12 };
		fixture.ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "Player" }, opponent
		});
		fixture.RoundsService.GetAllAsync(7).Returns(new List<RoundModel> { new() { Id = 21, Number = 1 } });
		fixture.GamesService.GetAllAsync(7, 21).Returns(new List<GameModel>
		{
			new() { Id = 31, FirstParticipationId = 11, SecondParticipationId = 12 }
		});
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Contains(Text.AnonymousOpponent, Assert.Single(fixture.ViewModel.Rounds).Description);
		Assert.Equal(string.Empty, opponent.PlayerName);
	}

	[Fact]
	public async Task ListsOnlyThePlayersGamesAndSoloResults()
	{
		var fixture = new Fixture();
		fixture.RoundsService.GetAllAsync(7).Returns(new List<RoundModel>
		{
			new() { Id = 21, Number = 1 },
			new() { Id = 22, Number = 2 },
			new() { Id = 23, Number = 3 }
		});
		fixture.GamesService.GetAllAsync(7, 21).Returns(new List<GameModel>
		{
			new() { Id = 31, FirstParticipationId = 12, SecondParticipationId = 11, Outcome = MatchOutcomeEnum.FirstWin }
		});
		fixture.SoloService.GetAllAsync(7, 22).Returns(new List<RoundResultWithoutOpponentModel>
		{
			new() { Id = 32, ParticipationId = 11, Type = RoundResultWithoutOpponentTypeEnum.AssignedBye, Points = 1 }
		});
		fixture.SoloService.GetAllAsync(7, 23).Returns(new List<RoundResultWithoutOpponentModel>
		{
			new() { Id = 33, ParticipationId = 12, Type = RoundResultWithoutOpponentTypeEnum.AssignedBye, Points = 1 }
		});

		await fixture.ViewModel.OnAppearingAsync();

		Assert.True(fixture.ViewModel.IsLoaded, fixture.Error?.ToString());
		Assert.Equal(new uint[] { 21, 22 }, fixture.ViewModel.Rounds.Select(item => item.Id));
		Assert.Contains("Opponent", fixture.ViewModel.Rounds[0].Description);
		var solo = fixture.ViewModel.Rounds[1];
		Assert.Contains(Text.SoloAssigned, solo.Description);
		Assert.Null(solo.RatingEstimate);
	}

	[Theory]
	[InlineData(true, "1", "+6", "-1.21")]
	[InlineData(false, "0", "-9", "+2.45")]
	public async Task GameRowShowsThePlayersScoreAndSignedEstimates(bool playerIsFirst, string score,
		string fide, string fada)
	{
		var fixture = new Fixture();
		fixture.TournamentsService.GetAsync(7).Returns(new TournamentModel
		{
			Id = 7, IsFide = true, NationalFederationId = FederationModel.FadaId
		});
		fixture.RoundsService.GetAllAsync(7).Returns(new List<RoundModel> { new() { Id = 21, Number = 2 } });
		fixture.GamesService.GetAllAsync(7, 21).Returns(new List<GameModel>
		{
			new()
			{
				Id = 31, FirstParticipationId = playerIsFirst ? 11u : 12u,
				SecondParticipationId = playerIsFirst ? 12u : 11u, Outcome = MatchOutcomeEnum.FirstWin,
				FirstFideRatingChange = 6m, SecondFideRatingChange = -9m,
				FirstFadaRatingChange = -1.214m, SecondFadaRatingChange = 2.454m
			}
		});

		await fixture.ViewModel.OnAppearingAsync();

		var row = Assert.Single(fixture.ViewModel.Rounds);
		var culture = CultureInfo.CurrentUICulture;
		Assert.Equal(string.Format(culture, Text.PersonalGameResultFormat, 2, score), row.Title);
		Assert.Equal(string.Format(culture, Text.PersonalGameFormat, "Opponent"), row.Description);
		Assert.Equal(string.Join('\n',
			string.Format(culture, Text.PersonalGameFideChangeFormat, fide),
			string.Format(culture, Text.PersonalGameFadaChangeFormat,
				fada.Replace(".", culture.NumberFormat.NumberDecimalSeparator))), row.RatingEstimate);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task MissingEstimateUsesThePlayersSide(bool playerIsFirst)
	{
		var fixture = new Fixture();
		fixture.TournamentsService.GetAsync(7).Returns(new TournamentModel
		{
			Id = 7, IsFide = true, NationalFederationId = FederationModel.FadaId
		});
		fixture.RoundsService.GetAllAsync(7).Returns(new List<RoundModel> { new() { Id = 21, Number = 1 } });
		fixture.GamesService.GetAllAsync(7, 21).Returns(new List<GameModel>
		{
			new()
			{
				Id = 31, FirstParticipationId = playerIsFirst ? 11u : 12u,
				SecondParticipationId = playerIsFirst ? 12u : 11u, Outcome = MatchOutcomeEnum.FirstWin,
				FirstFideRatingChange = playerIsFirst ? null : 0m,
				SecondFideRatingChange = playerIsFirst ? 0m : null,
				FirstFadaRatingChange = playerIsFirst ? 0m : null,
				SecondFadaRatingChange = playerIsFirst ? null : 0m
			}
		});

		await fixture.ViewModel.OnAppearingAsync();

		Assert.True(fixture.ViewModel.IsLoaded, fixture.Error?.ToString());
		var row = Assert.Single(fixture.ViewModel.Rounds);
		Assert.Equal(string.Join('\n', Text.PersonalFideNotCalculated,
			string.Format(CultureInfo.CurrentUICulture, Text.PersonalGameFadaChangeFormat, "0")), row.RatingEstimate);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task PendingGamesDoNotShowMissingEstimateWarnings(bool systemsEnabled)
	{
		var fixture = new Fixture();
		fixture.TournamentsService.GetAsync(7).Returns(new TournamentModel
		{
			Id = 7, IsFide = systemsEnabled,
			NationalFederationId = systemsEnabled ? FederationModel.FadaId : null
		});
		fixture.RoundsService.GetAllAsync(7).Returns(new List<RoundModel> { new() { Id = 21, Number = 1 } });
		fixture.GamesService.GetAllAsync(7, 21).Returns(new List<GameModel>
		{
			new() { Id = 31, FirstParticipationId = 11, SecondParticipationId = 12 }
		});

		await fixture.ViewModel.OnAppearingAsync();

		Assert.True(fixture.ViewModel.IsLoaded, fixture.Error?.ToString());
		var row = Assert.Single(fixture.ViewModel.Rounds);
		Assert.Contains(Text.GamePending, row.Title);
		Assert.Null(row.RatingEstimate);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task FadaWarningIsShownOnlyWhenFadaIsActive(bool fadaEnabled)
	{
		var fixture = new Fixture();
		fixture.TournamentsService.GetAsync(7).Returns(new TournamentModel
		{
			Id = 7, NationalFederationId = fadaEnabled ? FederationModel.FadaId : null
		});
		fixture.RoundsService.GetAllAsync(7).Returns(new List<RoundModel> { new() { Id = 21, Number = 1 } });
		fixture.GamesService.GetAllAsync(7, 21).Returns(new List<GameModel>
		{
			new()
			{
				Id = 31, FirstParticipationId = 11, SecondParticipationId = 12, Outcome = MatchOutcomeEnum.FirstWin,
				FirstFideRatingChange = 3m
			}
		});

		await fixture.ViewModel.OnAppearingAsync();

		Assert.True(fixture.ViewModel.IsLoaded, fixture.Error?.ToString());
		var row = Assert.Single(fixture.ViewModel.Rounds);
		Assert.Equal(fadaEnabled ? Text.PersonalFadaNotCalculated : null, row.RatingEstimate);
	}

	[Fact]
	public async Task AddingGameOpensFormWithoutRequestingOrCreatingARound()
	{
		var fixture = new Fixture();
		await fixture.ViewModel.OnAppearingAsync();

		await ExecuteAsync(fixture.ViewModel.AddRoundCommand);

		await fixture.RoundsService.DidNotReceive().SaveAsync(Arg.Any<RoundModel>());
		await fixture.Navigation.Received(1).GoToAddPersonalGameAsync(7, 11);
	}

	[Fact]
	public async Task AddingSoloResultOpensSeparateForm()
	{
		var fixture = new Fixture();
		await fixture.ViewModel.OnAppearingAsync();

		await ExecuteAsync(fixture.ViewModel.AddSoloCommand);

		await fixture.Navigation.Received(1).GoToAddPersonalSoloAsync(7, 11);
		await fixture.RoundsService.DidNotReceive().SaveAsync(Arg.Any<RoundModel>());
	}

	[Fact]
	public async Task NavigationFailureIsReported()
	{
		var fixture = new Fixture();
		fixture.Navigation.GoToAddPersonalGameAsync(7, 11).Returns(Task.FromException(new InvalidOperationException()));
		await fixture.ViewModel.OnAppearingAsync();

		await ExecuteAsync(fixture.ViewModel.AddRoundCommand);

		await fixture.Alerts.Received().ShowToastAsync(Text.ParticipationNavigationError);
		await fixture.RoundsService.DidNotReceive().SaveAsync(Arg.Any<RoundModel>());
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
			RoundsService = Substitute.For<IRoundsService>();
			GamesService = Substitute.For<IGamesService>();
			SoloService = Substitute.For<IRoundResultsWithoutOpponentService>();
			RoundsService.GetAllAsync(7).Returns(new List<RoundModel>());
			GamesService.GetAllAsync(7, Arg.Any<uint>()).Returns(new List<GameModel>());
			SoloService.GetAllAsync(7, Arg.Any<uint>()).Returns(new List<RoundResultWithoutOpponentModel>());
			Navigation = Substitute.For<INavigationService>();
			Alerts = Substitute.For<IAlertService>();
			var analyticsService = Substitute.For<IAnalyticsService>();
			analyticsService.When(service => service.SendError(Arg.Any<Exception>()))
				.Do(call => Error = call.Arg<Exception>());
			ParticipationsService = Substitute.For<ITournamentParticipationsService>();
			TournamentsService = Substitute.For<ITournamentsService>();
			TournamentsService.GetAsync(7).Returns(new TournamentModel { Id = 7, IsFide = true });
			ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
			{
				new() { Id = 11, PlayerName = "Player" },
				new() { Id = 12, PlayerName = "Opponent" }
			});
			var services = new ServiceCollection()
				.AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
				.AddSingleton(analyticsService)
				.AddSingleton(Alerts)
				.AddSingleton(Navigation)
				.AddSingleton(ParticipationsService)
				.AddSingleton(TournamentsService)
				.AddSingleton(RoundsService)
				.AddSingleton(GamesService)
				.AddSingleton(SoloService)
				.BuildServiceProvider();
			ViewModel = new ParticipationDetailViewModel(services);
			ViewModel.SetData(7, 11);
		}

		public IRoundsService RoundsService { get; }
		public IGamesService GamesService { get; }
		public ITournamentParticipationsService ParticipationsService { get; }
		public ITournamentsService TournamentsService { get; }
		public IRoundResultsWithoutOpponentService SoloService { get; }
		public INavigationService Navigation { get; }
		public IAlertService Alerts { get; }
		public Exception? Error { get; private set; }
		public ParticipationDetailViewModel ViewModel { get; }
	}
}
