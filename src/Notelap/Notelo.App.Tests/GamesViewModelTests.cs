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
	[InlineData(false, false)]
	[InlineData(true, false)]
	[InlineData(false, true)]
	[InlineData(true, true)]
	public async Task AnonymousRatingFieldsFollowTournamentFederations(bool fide, bool fada)
	{
		var fixture = new Fixture();
		fixture.TournamentsService.GetAsync(7).Returns(new TournamentModel
		{
			Id = 7, IsFide = fide, NationalFederationId = fada ? FederationModel.FadaId : null
		});
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Equal(fide, fixture.ViewModel.ShowFideRating);
		Assert.Equal(fada, fixture.ViewModel.ShowFadaRating);
	}

	[Fact]
	public async Task AnonymousDraftRemainsOnItsSideWhenSearchAddsAPlayer()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SecondIndex = 2;
		fixture.ViewModel.SecondAnonymousFide = "1500";
		await ExecuteAsync(fixture.ViewModel.SearchFirstCommand);
		var callback = (Action<uint>)fixture.Navigation.ReceivedCalls()
			.Single(call => call.GetMethodInfo().Name == nameof(INavigationService.GoToSearchPlayerForGameAsync))
			.GetArguments()[1]!;
		fixture.ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "First" },
			new() { Id = 12, PlayerName = "Second" },
			new() { Id = 14, PlayerName = "New" }
		});
		callback(14);
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Equal(2, fixture.ViewModel.FirstIndex);
		Assert.Equal(3, fixture.ViewModel.SecondIndex);
		Assert.Equal("1500", fixture.ViewModel.SecondAnonymousFide);
	}

	[Fact]
	public async Task AnonymousOpponentDraftSurvivesReloadSwapAndNavigationFailure()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>()).Returns(21u);
		fixture.Navigation.GoBackAsync().Returns(Task.FromException(new InvalidOperationException()), Task.CompletedTask);
		fixture.GamesService.SaveWithAnonymousOpponentAsync(Arg.Any<GameModel>(), 11, 1650, 1550).Returns(call =>
		{
			var game = call.Arg<GameModel>();
			if (game.FirstParticipationId == 0)
				game.FirstParticipationId = 13;
			if (game.SecondParticipationId == 0)
				game.SecondParticipationId = 13;
			return 42u;
		});
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SecondIndex = 2;
		fixture.ViewModel.SecondAnonymousFide = "1650";
		fixture.ViewModel.SecondAnonymousFada = "1550";
		fixture.ViewModel.RoundNumberText = "3";
		await ExecuteAsync(fixture.ViewModel.SwapColorsCommand);
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Equal(2, fixture.ViewModel.FirstIndex);
		Assert.Equal("1650", fixture.ViewModel.FirstAnonymousFide);
		Assert.Equal("1550", fixture.ViewModel.FirstAnonymousFada);
		Assert.True(fixture.ViewModel.ShowFideRating);
		Assert.True(fixture.ViewModel.ShowFadaRating);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.GamesService.Received(1).SaveWithAnonymousOpponentAsync(
			Arg.Is<GameModel>(game => game.Id == 42 && game.FirstParticipationId == 13 && game.SecondParticipationId == 11),
			11, 1650, 1550);
		await fixture.RoundsService.Received(1).SaveAsync(Arg.Any<RoundModel>());
	}

	[Fact]
	public async Task EditingUnnamedOpponentRestoresRatingsWithoutMakingItSelectableForOtherGames()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForPersonalResult(7, 9, 11);
		fixture.RoundsService.GetAsync(7, 9).Returns(new RoundModel { Id = 9, Number = 3 });
		fixture.ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "First" },
			new() { Id = 12, PlayerName = "Second" },
			new() { Id = 13, FideRating = 1700, FadaRating = 1600 }
		});
		fixture.GamesService.GetAllAsync(7, 9).Returns(new List<GameModel>
		{
			new() { Id = 42, FirstParticipationId = 13, SecondParticipationId = 11 }
		});
		await fixture.ViewModel.OnAppearingAsync();
		Assert.True(fixture.ViewModel.IsLoaded);
		Assert.Equal(3, fixture.ViewModel.PersonalParticipantNames.Count);
		Assert.Equal(2, fixture.ViewModel.FirstIndex);
		Assert.Equal("1700", fixture.ViewModel.FirstAnonymousFide);
		Assert.Equal("1600", fixture.ViewModel.FirstAnonymousFada);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.GamesService.Received().SaveWithAnonymousOpponentAsync(
			Arg.Is<GameModel>(game => game.Id == 42 && game.FirstParticipationId == 13), 11, 1700, 1600);
	}

	[Fact]
	public async Task InvalidAnonymousRatingIsNotSavedAndNamedSelectionUsesOrdinarySave()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>()).Returns(21u);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.RoundNumberText = "3";
		fixture.ViewModel.SecondIndex = 2;
		fixture.ViewModel.SecondAnonymousFide = "-1";
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.GamesService.DidNotReceive().SaveWithAnonymousOpponentAsync(Arg.Any<GameModel>(), 11, Arg.Any<int?>(), Arg.Any<int?>());
		fixture.ViewModel.SecondIndex = 1;
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.GamesService.Received().SaveAsync(Arg.Is<GameModel>(game => game.SecondParticipationId == 12));
		Assert.Equal("-1", fixture.ViewModel.SecondAnonymousFide);
	}

	[Fact]
	public async Task PersonalPlayerNamesContainOnlyNamesInParticipantOrder()
	{
		var fixture = new Fixture();
		fixture.ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "First", Club = "Club", FideRating = 1500 },
			new() { Id = 12, PlayerName = "Second", Club = "Other", FideRating = 1600 }
		});
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);

		await fixture.ViewModel.OnAppearingAsync();

		Assert.Equal(new[] { "First", "Second", Text.AnonymousOpponent }, fixture.ViewModel.PersonalParticipantNames);
		Assert.Contains("Club", fixture.ViewModel.ParticipantNames[0]);
		Assert.Equal(0, fixture.ViewModel.FirstIndex);
	}

	[Theory]
	[InlineData(null)]
	[InlineData(11u)]
	public async Task NonFideGamesOmitFideFromPlayerLabelsAndEstimates(uint? participationId)
	{
		var fixture = new Fixture();
		fixture.TournamentsService.GetAsync(7).Returns(new TournamentModel
		{
			Id = 7, NationalFederationId = FederationModel.FadaId
		});
		fixture.ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "First", Club = "Club", FideRating = 1700, FadaRatingChange = 4m },
			new() { Id = 12, PlayerName = "Second" }
		});
		fixture.GamesService.GetAllAsync(7, 9).Returns(new List<GameModel>
		{
			new() { Id = 42, FirstParticipationId = 11, SecondParticipationId = 12 }
		});
		fixture.ViewModel.SetData(7, 9, participationId);

		await fixture.ViewModel.OnAppearingAsync();

		var game = Assert.Single(fixture.ViewModel.Games);
		Assert.Contains("Club", game.Description);
		Assert.DoesNotContain("FIDE", game.Description);
		if (participationId.HasValue)
		{
			Assert.Contains("FADA 4", fixture.ViewModel.PersonalEstimate);
			Assert.DoesNotContain("FIDE", fixture.ViewModel.PersonalEstimate);
		}
	}

	[Fact]
	public async Task NewGameDefaultsToPlayedAndClearsAbsencesWhenPlayedAgain()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Equal(0, fixture.ViewModel.PersonalPlayedIndex);
		Assert.Equal(1, fixture.ViewModel.PlayedIndex);

		fixture.ViewModel.PersonalPlayedIndex = 1;
		fixture.ViewModel.FirstAbsent = true;
		fixture.ViewModel.SecondAbsent = true;
		Assert.Equal(2, fixture.ViewModel.PlayedIndex);
		fixture.ViewModel.PersonalPlayedIndex = 0;

		Assert.Equal(1, fixture.ViewModel.PlayedIndex);
		Assert.False(fixture.ViewModel.FirstAbsent);
		Assert.False(fixture.ViewModel.SecondAbsent);
	}

	[Fact]
	public async Task CreatedPlayerIsSelectedOnRequestedSideAfterReload()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.RoundNumberText = "3";
		await ExecuteAsync(fixture.ViewModel.CreateSecondCommand);
		var callback = fixture.Navigation.ReceivedCalls()
			.Single(call => call.GetMethodInfo().Name == nameof(INavigationService.GoToCreatePlayerForGameAsync))
			.GetArguments()[1] as Action<uint>;
		Assert.NotNull(callback);
		fixture.ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "First" },
			new() { Id = 12, PlayerName = "Second" },
			new() { Id = 13, PlayerName = "New" }
		});
		callback(13);

		await fixture.ViewModel.OnAppearingAsync();

		Assert.Equal(2, fixture.ViewModel.SecondIndex);
		Assert.Equal(0, fixture.ViewModel.FirstIndex);
		Assert.Equal("3", fixture.ViewModel.RoundNumberText);
	}

	[Fact]
	public async Task SeparateSoloFormCreatesRoundAndReturns()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalSolo(7, 11);
		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>()).Returns(21u);
		fixture.RoundResultsWithoutOpponentService.SaveAsync(Arg.Any<RoundResultWithoutOpponentModel>()).Returns(43u);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.RoundNumberText = "3";

		await ExecuteAsync(fixture.ViewModel.SaveSoloCommand);

		Assert.True(fixture.ViewModel.IsNewPersonalSolo);
		Assert.False(fixture.ViewModel.IsNewPersonalGame);
		await fixture.RoundResultsWithoutOpponentService.Received().SaveAsync(
			Arg.Is<RoundResultWithoutOpponentModel>(result => result.RoundId == 21 && result.ParticipationId == 11));
		await fixture.Navigation.Received().GoBackAsync();
	}

	[Theory]
	[InlineData(null, 2)]
	[InlineData(true, 0)]
	[InlineData(false, 1)]
	public async Task ExistingPersonalGamePreservesPlayedStateAndOverrides(bool? played, int personalIndex)
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForPersonalResult(7, 9, 11);
		fixture.RoundsService.GetAsync(7, 9).Returns(new RoundModel { Id = 9, Number = 3 });
		fixture.GamesService.GetAllAsync(7, 9).Returns(new List<GameModel>
		{
			new() { Id = 42, FirstParticipationId = 11, SecondParticipationId = 12,
				WasPlayed = played, CountsForFide = false, CountsForFada = true }
		});
		fixture.GamesService.SaveAsync(Arg.Any<GameModel>()).Returns(42u);

		await fixture.ViewModel.OnAppearingAsync();

		Assert.True(fixture.ViewModel.IsLoaded);
		Assert.True(fixture.ViewModel.IsPersonalGameEditor);
		Assert.False(fixture.ViewModel.IsPersonalSoloEditor);
		Assert.Equal("3", fixture.ViewModel.RoundNumberText);
		Assert.Equal(personalIndex, fixture.ViewModel.PersonalPlayedIndex);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.GamesService.Received().SaveAsync(Arg.Is<GameModel>(game =>
			game.Id == 42 && game.RoundId == 9 && game.WasPlayed == played &&
			game.CountsForFide == false && game.CountsForFada == true));
		await fixture.Navigation.Received().GoBackAsync();
	}

	[Fact]
	public async Task ExistingPersonalSoloIsEditedSeparatelyAndReturns()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForPersonalResult(7, 9, 11);
		fixture.RoundsService.GetAsync(7, 9).Returns(new RoundModel { Id = 9, Number = 4 });
		fixture.RoundResultsWithoutOpponentService.GetAllAsync(7, 9).Returns(new List<RoundResultWithoutOpponentModel>
		{
			new() { Id = 43, ParticipationId = 11, Type = RoundResultWithoutOpponentTypeEnum.RequestedBye, Points = 0.5m }
		});
		fixture.RoundResultsWithoutOpponentService.SaveAsync(Arg.Any<RoundResultWithoutOpponentModel>()).Returns(43u);

		await fixture.ViewModel.OnAppearingAsync();
		await ExecuteAsync(fixture.ViewModel.SaveSoloCommand);

		Assert.True(fixture.ViewModel.IsPersonalSoloEditor);
		Assert.False(fixture.ViewModel.IsPersonalGameEditor);
		Assert.Equal("4", fixture.ViewModel.RoundNumberText);
		await fixture.RoundResultsWithoutOpponentService.Received().SaveAsync(
			Arg.Is<RoundResultWithoutOpponentModel>(result => result.Id == 43 && result.RoundId == 9));
		await fixture.Navigation.Received().GoBackAsync();
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task SelectingPlayerReturnsToTheRequestedSide(bool first)
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SecondIndex = 1;
		await ExecuteAsync(first ? fixture.ViewModel.SearchFirstCommand : fixture.ViewModel.SearchSecondCommand);
		var callback = (Action<uint>)fixture.Navigation.ReceivedCalls()
			.Single(call => call.GetMethodInfo().Name == nameof(INavigationService.GoToSearchPlayerForGameAsync))
			.GetArguments()[1]!;
		fixture.ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "First" },
			new() { Id = 12, PlayerName = "Second" },
			new() { Id = 13, PlayerName = "New" }
		});
		callback(13);

		await fixture.ViewModel.OnAppearingAsync();

		Assert.Equal(first ? 2 : 0, fixture.ViewModel.FirstIndex);
		Assert.Equal(first ? 1 : 2, fixture.ViewModel.SecondIndex);
	}

	[Fact]
	public async Task NewPersonalGameLoadsWithoutCreatingARoundAndPreservesDraftOnReturn()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SecondIndex = 1;
		fixture.ViewModel.OutcomeIndex = 1;
		fixture.ViewModel.RoundNumberText = "3";

		await fixture.ViewModel.OnAppearingAsync();

		Assert.True(fixture.ViewModel.IsLoaded);
		Assert.True(fixture.ViewModel.IsNewPersonalGame);
		Assert.Equal(1, fixture.ViewModel.SecondIndex);
		Assert.Equal(1, fixture.ViewModel.OutcomeIndex);
		Assert.Equal("3", fixture.ViewModel.RoundNumberText);
		await fixture.RoundsService.DidNotReceive().SaveAsync(Arg.Any<RoundModel>());
		await fixture.GamesService.DidNotReceive().GetAllAsync(7, 0);
	}

	[Theory]
	[InlineData(0, 0)]
	[InlineData(1, 3)]
	[InlineData(2, 2)]
	[InlineData(3, 1)]
	[InlineData(4, 4)]
	public async Task SwappingColorsPreservesPlayersResultAndAbsences(int initialOutcome, int expectedOutcome)
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SecondIndex = 1;
		fixture.ViewModel.OutcomeIndex = initialOutcome;
		fixture.ViewModel.FirstAbsent = true;
		fixture.ViewModel.RoundNumberText = "3";

		await ExecuteAsync(fixture.ViewModel.SwapColorsCommand);
		await fixture.ViewModel.OnAppearingAsync();

		Assert.Equal(1, fixture.ViewModel.FirstIndex);
		Assert.Equal(0, fixture.ViewModel.SecondIndex);
		Assert.False(fixture.ViewModel.LockFirst);
		Assert.True(fixture.ViewModel.LockSecond);
		Assert.Equal(expectedOutcome, fixture.ViewModel.OutcomeIndex);
		Assert.False(fixture.ViewModel.FirstAbsent);
		Assert.True(fixture.ViewModel.SecondAbsent);
		Assert.Equal("3", fixture.ViewModel.RoundNumberText);

		await ExecuteAsync(fixture.ViewModel.SwapColorsCommand);

		Assert.Equal(0, fixture.ViewModel.FirstIndex);
		Assert.Equal(1, fixture.ViewModel.SecondIndex);
		Assert.True(fixture.ViewModel.LockFirst);
		Assert.False(fixture.ViewModel.LockSecond);
		Assert.Equal(initialOutcome, fixture.ViewModel.OutcomeIndex);
		Assert.True(fixture.ViewModel.FirstAbsent);
		Assert.False(fixture.ViewModel.SecondAbsent);
	}

	[Fact]
	public async Task SwappingBeforeChoosingOpponentSavesPlayerAsBlack()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>()).Returns(21u);
		fixture.GamesService.SaveAsync(Arg.Any<GameModel>()).Returns(42u);
		await fixture.ViewModel.OnAppearingAsync();

		await ExecuteAsync(fixture.ViewModel.SwapColorsCommand);
		fixture.ViewModel.FirstIndex = 1;
		fixture.ViewModel.OutcomeIndex = 3;
		fixture.ViewModel.RoundNumberText = "3";
		await ExecuteAsync(fixture.ViewModel.SaveCommand);

		await fixture.GamesService.Received().SaveAsync(Arg.Is<GameModel>(game =>
			game.FirstParticipationId == 12 && game.SecondParticipationId == 11 &&
			game.Outcome == MatchOutcomeEnum.SecondWin));
	}

	[Fact]
	public async Task SwappingExistingPersonalGamePreservesWinnerWhenSaved()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(7, 9, 11);
		fixture.GamesService.GetAllAsync(7, 9).Returns(new List<GameModel>
		{
			new() { Id = 42, FirstParticipationId = 12, SecondParticipationId = 11, Outcome = MatchOutcomeEnum.SecondWin }
		});
		fixture.GamesService.SaveAsync(Arg.Any<GameModel>()).Returns(42u);
		await fixture.ViewModel.OnAppearingAsync();

		await ExecuteAsync(fixture.ViewModel.SwapColorsCommand);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);

		await fixture.GamesService.Received().SaveAsync(Arg.Is<GameModel>(game =>
			game.Id == 42 && game.FirstParticipationId == 11 && game.SecondParticipationId == 12 &&
			game.Outcome == MatchOutcomeEnum.FirstWin));
	}

	[Fact]
	public async Task PersonalFormSectionsPreserveDraftWhenCollapsedAndReturning()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		await fixture.ViewModel.OnAppearingAsync();
		Assert.False(fixture.ViewModel.IsAdvancedExpanded);
		Assert.False(fixture.ViewModel.IsSoloExpanded);

		await ExecuteAsync(fixture.ViewModel.ToggleAdvancedCommand);
		await ExecuteAsync(fixture.ViewModel.ToggleSoloCommand);
		fixture.ViewModel.FideIndex = 2;
		fixture.ViewModel.SoloReason = "Bye";
		await fixture.ViewModel.OnAppearingAsync();
		Assert.True(fixture.ViewModel.IsAdvancedExpanded);
		Assert.True(fixture.ViewModel.IsSoloExpanded);
		await ExecuteAsync(fixture.ViewModel.ToggleAdvancedCommand);
		await ExecuteAsync(fixture.ViewModel.ToggleSoloCommand);

		Assert.Equal(2, fixture.ViewModel.FideIndex);
		Assert.Equal("Bye", fixture.ViewModel.SoloReason);
		Assert.False(fixture.ViewModel.IsAdvancedExpanded);
		Assert.False(fixture.ViewModel.IsSoloExpanded);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task NewPersonalGameSavesInExistingOrNewRound(bool exists)
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		fixture.RoundsService.GetAllAsync(7).Returns(exists
			? new List<RoundModel> { new() { Id = 21, Number = 3 } } : new List<RoundModel>());
		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>()).Returns(21u);
		fixture.GamesService.SaveAsync(Arg.Any<GameModel>()).Returns(42u);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SecondIndex = 1;
		fixture.ViewModel.OutcomeIndex = 1;
		fixture.ViewModel.RoundNumberText = "3";

		await ExecuteAsync(fixture.ViewModel.SaveCommand);

		await fixture.GamesService.Received().SaveAsync(Arg.Is<GameModel>(game =>
			game.RoundId == 21 && game.FirstParticipationId == 11 && game.SecondParticipationId == 12));
		await fixture.RoundsService.Received(exists ? 0 : 1).SaveAsync(Arg.Any<RoundModel>());
		await fixture.Navigation.Received().GoBackAsync();
	}

	[Theory]
	[InlineData("")]
	[InlineData("0")]
	[InlineData("abc")]
	public async Task NewPersonalGameRequiresValidRoundOnSave(string number)
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SecondIndex = 1;
		fixture.ViewModel.RoundNumberText = number;

		await ExecuteAsync(fixture.ViewModel.SaveCommand);

		await fixture.Alerts.Received().ShowToastAsync(Text.InvalidRoundNumber);
		await fixture.RoundsService.DidNotReceive().SaveAsync(Arg.Any<RoundModel>());
		await fixture.GamesService.DidNotReceive().SaveAsync(Arg.Any<GameModel>());
	}

	[Fact]
	public async Task NewPersonalSoloResultUsesRoundFromForm()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>()).Returns(21u);
		fixture.RoundResultsWithoutOpponentService.SaveAsync(Arg.Any<RoundResultWithoutOpponentModel>()).Returns(43u);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.RoundNumberText = "3";

		await ExecuteAsync(fixture.ViewModel.SaveSoloCommand);

		await fixture.RoundResultsWithoutOpponentService.Received().SaveAsync(
			Arg.Is<RoundResultWithoutOpponentModel>(result => result.RoundId == 21 && result.ParticipationId == 11));
		await fixture.Navigation.Received().GoBackAsync();
	}

	[Fact]
	public async Task NavigationFailureAfterSaveDoesNotDuplicateGameOnRetry()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>()).Returns(21u);
		fixture.GamesService.SaveAsync(Arg.Any<GameModel>()).Returns(42u);
		fixture.Navigation.GoBackAsync().Returns(Task.FromException(new InvalidOperationException()), Task.CompletedTask);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SecondIndex = 1;
		fixture.ViewModel.RoundNumberText = "3";

		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);

		await fixture.RoundsService.Received(1).SaveAsync(Arg.Any<RoundModel>());
		await fixture.GamesService.Received(1).SaveAsync(Arg.Is<GameModel>(game => game.Id == 42 && game.RoundId == 21));
		await fixture.Alerts.Received().ShowToastAsync(Text.ParticipationNavigationError);
	}

	[Fact]
	public async Task FailedGameSaveReusesRoundOnRetry()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		fixture.RoundsService.GetAllAsync(7).Returns(
			new List<RoundModel>(),
			new List<RoundModel> { new() { Id = 21, Number = 3 } });
		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>()).Returns(21u);
		fixture.GamesService.SaveAsync(Arg.Any<GameModel>()).Returns(
			Task.FromException<uint>(new InvalidOperationException()), Task.FromResult(42u));
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SecondIndex = 1;
		fixture.ViewModel.RoundNumberText = "3";

		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);

		await fixture.RoundsService.Received(1).SaveAsync(Arg.Any<RoundModel>());
		await fixture.GamesService.Received(2).SaveAsync(Arg.Is<GameModel>(game => game.RoundId == 21 && game.Id == 0));
		await fixture.Alerts.Received().ShowToastAsync(Text.GameSaveError);
		await fixture.Navigation.Received(1).GoBackAsync();
	}

	[Fact]
	public async Task SamePlayerCannotCreateAnEmptyRound()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetDataForNewPersonalGame(7, 11);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.SecondIndex = 0;
		fixture.ViewModel.RoundNumberText = "3";

		await ExecuteAsync(fixture.ViewModel.SaveCommand);

		await fixture.Alerts.Received().ShowToastAsync(Text.GameInvalid);
		await fixture.RoundsService.DidNotReceive().SaveAsync(Arg.Any<RoundModel>());
	}

	[Fact]
	public async Task PersonalGameRestoresPlayerOnEitherSideAndFiltersOtherGames()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(7, 9, 11);
		fixture.GamesService.GetAllAsync(7, 9).Returns(new List<GameModel>
		{
			new() { Id = 42, FirstParticipationId = 12, SecondParticipationId = 11, Outcome = MatchOutcomeEnum.FirstWin }
		});

		await fixture.ViewModel.OnAppearingAsync();

		Assert.Single(fixture.ViewModel.Games);
		Assert.True(fixture.ViewModel.IsEditing);
		Assert.False(fixture.ViewModel.LockFirst);
		Assert.True(fixture.ViewModel.LockSecond);
		Assert.Equal(0, fixture.ViewModel.SoloParticipantIndex);
		Assert.Equal(0, fixture.ViewModel.SecondIndex);
	}

	[Fact]
	public async Task PersonalGameSelectsPlayerAndReturnsToGameAfterCreatingOpponent()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(7, 9, 11);
		await fixture.ViewModel.OnAppearingAsync();

		Assert.Equal(0, fixture.ViewModel.FirstIndex);
		Assert.True(fixture.ViewModel.LockFirst);
		Assert.Equal(0, fixture.ViewModel.SoloParticipantIndex);
		await ExecuteAsync(fixture.ViewModel.AddAnonymousCommand);
		await fixture.Navigation.Received(1).GoToCreateOpponentAsync(7);
		await ExecuteAsync(fixture.ViewModel.AddPlayerCommand);
		await fixture.Navigation.Received(1).GoToSearchPlayerForPersonalGameAsync(7);
	}

	[Fact]
	public async Task PersonalSoloResultIsRestored()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(7, 9, 11);
		fixture.RoundResultsWithoutOpponentService.GetAllAsync(7, 9).Returns(new List<RoundResultWithoutOpponentModel>
		{
			new() { Id = 43, ParticipationId = 11, Type = RoundResultWithoutOpponentTypeEnum.RequestedBye, Points = 0.5m }
		});

		await fixture.ViewModel.OnAppearingAsync();

		Assert.True(fixture.ViewModel.IsEditingSolo);
		Assert.Equal(1, fixture.ViewModel.SoloTypeIndex);
		Assert.Single(fixture.ViewModel.SoloResults);
	}

	[Fact]
	public async Task PersonalEstimateRefreshesAfterSaving()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(7, 9, 11);
		var player = new ParticipationModel { Id = 11, PlayerName = "First", FideRatingChange = 5m };
		fixture.ParticipationsService.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			player, new() { Id = 12, PlayerName = "Second" }
		});
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Contains("5", fixture.ViewModel.PersonalEstimate);
		player.FideRatingChange = 10m;
		fixture.ViewModel.SecondIndex = 1;
		fixture.GamesService.SaveAsync(Arg.Any<GameModel>()).Returns(42u);

		await ExecuteAsync(fixture.ViewModel.SaveCommand);

		Assert.Contains("10", fixture.ViewModel.PersonalEstimate);
	}

	[Fact]
	public async Task FailedReloadClearsPersonalEstimate()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(7, 9, 11);
		await fixture.ViewModel.OnAppearingAsync();
		Assert.NotEmpty(fixture.ViewModel.PersonalEstimate);
		fixture.GamesService.GetAllAsync(7, 9)
			.Returns(Task.FromException<List<GameModel>>(new InvalidOperationException()));

		await fixture.ViewModel.OnAppearingAsync();

		Assert.False(fixture.ViewModel.IsLoaded);
		Assert.Empty(fixture.ViewModel.PersonalEstimate);
		await fixture.Alerts.Received().ShowToastAsync(Text.GamesLoadError);
	}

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
			RoundsService = Substitute.For<IRoundsService>();
			TournamentsService = Substitute.For<ITournamentsService>();
			TournamentsService.GetAsync(7).Returns(new TournamentModel { Id = 7, IsFide = true, NationalFederationId = FederationModel.FadaId });
			RoundsService.GetAllAsync(7).Returns(new List<RoundModel>());
			RoundResultsWithoutOpponentService.GetSuggestedPoints(Arg.Any<RoundResultWithoutOpponentTypeEnum>()).Returns(call =>
				call.Arg<RoundResultWithoutOpponentTypeEnum>() switch
				{
					RoundResultWithoutOpponentTypeEnum.AssignedBye => 1m,
					RoundResultWithoutOpponentTypeEnum.RequestedBye => 0.5m,
					_ => 0m
				});
			Alerts = Substitute.For<IAlertService>();
			Navigation = Substitute.For<INavigationService>();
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
				.AddSingleton(RoundsService)
				.AddSingleton(TournamentsService)
				.AddSingleton(Alerts)
				.AddSingleton(Navigation)
				.BuildServiceProvider();
			ViewModel = new GamesViewModel(services);
			ViewModel.SetData(7, 9);
		}

		public IGamesService GamesService { get; }
		public ITournamentParticipationsService ParticipationsService { get; }
		public IRoundResultsWithoutOpponentService RoundResultsWithoutOpponentService { get; }
		public IRoundsService RoundsService { get; }
		public ITournamentsService TournamentsService { get; }
		public IAlertService Alerts { get; }
		public INavigationService Navigation { get; }
		public GamesViewModel ViewModel { get; }
	}
}
