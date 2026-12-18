namespace Notelo.App.Tests;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Features.Tournaments.TournamentDetail;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using Xunit;

public class TournamentDetailViewModelTests
{
	[Fact]
	public async Task RoundsOpenForTheCurrentTournament()
	{
		var fixture = new Fixture();
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var subscription = fixture.ViewModel.OpenRoundsCommand.Execute()
			.Subscribe(_ => { }, completion.SetException, completion.SetResult);
		await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		await fixture.Navigation.Received(1).GoToRoundsAsync(7);
	}

	[Fact]
	public async Task ParticipantRowsOpenTheCorrespondingParticipationEvenWithMatchingNames()
	{
		var fixture = new Fixture();
		fixture.Participations.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "Alex" },
			new() { Id = 12, PlayerName = "Alex" }
		});

		await fixture.ViewModel.OnAppearingAsync();

		Assert.Equal(new uint[] { 11, 12 }, fixture.ViewModel.Participants.Select(item => item.Id));
		Assert.All(fixture.ViewModel.Participants, item => Assert.Equal("Alex", item.Name));
		var row = fixture.ViewModel.Participants[1];
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var subscription = row.Command.Execute(row.Id).Subscribe(_ => { }, completion.SetException, completion.SetResult);
		await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		await fixture.Navigation.Received(1).GoToParticipationDetailAsync(7, 12);
	}

	[Fact]
	public async Task ParticipantEstimatesShowAtMostTwoDecimalsAndKeepUnavailableValues()
	{
		var fixture = new Fixture();
		fixture.Tournaments.GetAsync(7).Returns(new TournamentModel { Id = 7, Name = "Open", IsFide = true });
		fixture.Participations.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "Alex", FideRating = 1966,
				FideRatingChange = 0.45454545m, FadaRatingChange = -0.456m }
		});

		await fixture.ViewModel.OnAppearingAsync();

		var participant = Assert.Single(fixture.ViewModel.Participants);
		Assert.Equal("Alex", participant.Name);
		Assert.Equal(string.Format(CultureInfo.CurrentUICulture, Text.ParticipantFormat,
			"1966", 0.45454545m.ToString("0.##", CultureInfo.CurrentUICulture),
			Text.NoRating, (-0.456m).ToString("0.##", CultureInfo.CurrentUICulture)), participant.Description);
	}

	[Fact]
	public async Task NonFideTournamentOmitsFideRatingsAndPlaceholdersFromParticipantRows()
	{
		var fixture = new Fixture();
		fixture.Tournaments.GetAsync(7).Returns(new TournamentModel
		{
			Id = 7, Name = "Open", NationalFederationId = FederationModel.FadaId
		});
		fixture.Participations.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "Alex", FideRating = 1966, FadaRating = 1820 },
			new() { Id = 12, PlayerName = "Sam", FadaRating = 0 }
		});

		await fixture.ViewModel.OnAppearingAsync();

		Assert.Collection(fixture.ViewModel.Participants,
			participant => Assert.StartsWith("FADA: 1820", participant.Description),
			participant => Assert.StartsWith("FADA: 0", participant.Description));
		Assert.All(fixture.ViewModel.Participants, participant =>
			Assert.DoesNotContain("FIDE", participant.Description));
	}

	[Fact]
	public async Task RefreshClearsParticipantsAndExcludesAlreadyAddedFavorites()
	{
		var fixture = new Fixture();
		fixture.Players.SearchAsync(null).Returns(new List<PlayerModel>
		{
			new() { Id = 1, Name = "Alex", IsFavorite = true },
			new() { Id = 2, Name = "Sam", IsFavorite = true }
		});
		fixture.Participations.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerId = 1, PlayerName = "Alex" }
		});

		await fixture.ViewModel.OnAppearingAsync();
		Assert.Single(fixture.ViewModel.Participants);
		Assert.Equal(new[] { "Sam" }, fixture.ViewModel.FavoritePlayerNames);

		fixture.Participations.GetAllAsync(7).Returns(new List<ParticipationModel>());
		await fixture.ViewModel.OnAppearingAsync();
		Assert.Empty(fixture.ViewModel.Participants);
		Assert.Equal(new[] { "Alex", "Sam" }, fixture.ViewModel.FavoritePlayerNames);
	}

	[Fact]
	public async Task NavigationFailureIsReported()
	{
		var fixture = new Fixture();
		fixture.Participations.GetAllAsync(7).Returns(new List<ParticipationModel>
		{
			new() { Id = 11, PlayerName = "Alex" }
		});
		fixture.Navigation.GoToParticipationDetailAsync(7, 11)
			   .Returns(Task.FromException(new InvalidOperationException()));
		await fixture.ViewModel.OnAppearingAsync();

		var row = fixture.ViewModel.Participants[0];
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var subscription = row.Command.Execute(row.Id).Subscribe(_ => { }, completion.SetException, completion.SetResult);
		await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		await fixture.Alerts.Received(1).ShowToastAsync(Text.ParticipationNavigationError);
	}

	private sealed class Fixture
	{
		public Fixture()
		{
			Tournaments = Substitute.For<ITournamentsService>();
			Participations = Substitute.For<ITournamentParticipationsService>();
			Players = Substitute.For<IPlayersService>();
			Navigation = Substitute.For<INavigationService>();
			Alerts = Substitute.For<IAlertService>();
			Tournaments.GetAsync(7).Returns(new TournamentModel { Id = 7, Name = "Open" });
			Tournaments.GetNationalFederationsAsync().Returns(new List<FederationModel>());
			Participations.GetAllAsync(7).Returns(new List<ParticipationModel>());
			Players.SearchAsync(null).Returns(new List<PlayerModel>());
			var services = new ServiceCollection()
				.AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
				.AddSingleton(Substitute.For<IAnalyticsService>())
				.AddSingleton(Tournaments)
				.AddSingleton(Participations)
				.AddSingleton(Players)
				.AddSingleton(Navigation)
				.AddSingleton(Alerts)
				.BuildServiceProvider();
			ViewModel = new TournamentDetailViewModel(services);
			ViewModel.SetData(7);
		}

		public ITournamentsService Tournaments { get; }
		public ITournamentParticipationsService Participations { get; }
		public IPlayersService Players { get; }
		public INavigationService Navigation { get; }
		public IAlertService Alerts { get; }
		public TournamentDetailViewModel ViewModel { get; }
	}
}
