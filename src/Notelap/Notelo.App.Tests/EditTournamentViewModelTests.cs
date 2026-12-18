namespace Notelo.App.Tests;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Notelo.App.Bases;
using Notelo.App.Controls.Validations;
using Notelo.App.Features.Tournaments.EditTournament;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.AppConfiguration;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using Xunit;

public class EditTournamentViewModelTests
{
	[Fact]
	public async Task LoadsNationalFederationsFromService()
	{
		var fixture = new Fixture();
		fixture.Tournaments.GetNationalFederationsAsync().Returns(new List<FederationModel>
		{
			new FederationModel(2, "FADA"),
			new FederationModel(3, "FEGAXA")
		});
		Assert.True(await fixture.ViewModel.LoadNationalFederationsAsync());
		Assert.Equal(new[] { "FADA", "FEGAXA" }, fixture.ViewModel.NationalFederations.Select(federation => federation.Name));
	}

	[Fact]
	public async Task FederationLoadFailureIsReported()
	{
		var fixture = new Fixture();
		fixture.Tournaments.GetNationalFederationsAsync().Returns(Task.FromException<List<FederationModel>>(new InvalidOperationException()));
		Assert.False(await fixture.ViewModel.LoadNationalFederationsAsync());
		await fixture.Alerts.Received(1).ShowToastAsync(Text.TournamentLoadError);
	}

	[Fact]
	public void SetDataLoadsExistingTournamentAndResetsForCreation()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(new TournamentModel
		{
			Id = 7,
			Name = "Open",
			StartDate = new DateOnly(2026, 1, 1),
			EndDate = new DateOnly(2026, 1, 2),
			Location = "Club",
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.FromSeconds(30),
			IsFide = true,
			NationalFederationId = 2,
			NationalKFactor = 20
		});
		Assert.False(fixture.ViewModel.IsCreating);
		Assert.Equal("Open", fixture.ViewModel.Name);
		Assert.Equal(new DateOnly(2026, 1, 2), fixture.ViewModel.EndDate);
		Assert.Equal(TimeSpan.FromMinutes(90), fixture.ViewModel.GameDuration);
		Assert.Equal(2u, fixture.ViewModel.NationalFederationId);
		Assert.Equal(20, fixture.ViewModel.NationalKFactor);
		fixture.ViewModel.SetData(null);
		Assert.True(fixture.ViewModel.IsCreating);
		Assert.Equal(string.Empty, fixture.ViewModel.Name);
		Assert.Null(fixture.ViewModel.EndDate);
		Assert.Null(fixture.ViewModel.GameDuration);
		Assert.Null(fixture.ViewModel.NationalFederationId);
		Assert.Null(fixture.ViewModel.NationalKFactor);
	}

	[Fact]
	public void SelectingFadaProposesKWhenTimeIsAvailable()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetGameDuration(15);
		fixture.ViewModel.SetGameIncrement(10);
		fixture.ViewModel.ChangeNationalFederation(FederationModel.FadaId);
		Assert.Equal(15, fixture.ViewModel.NationalKFactor);
	}

	[Fact]
	public void CreatingAfterEditingResetsCustomizedK()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(new TournamentModel
		{
			Id = 7,
			NationalFederationId = FederationModel.FadaId,
			NationalKFactor = 20,
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero
		});
		fixture.ViewModel.SetData(null);
		fixture.ViewModel.NationalFederationId = FederationModel.FadaId;

		fixture.ViewModel.SetGameDuration(15);
		fixture.ViewModel.SetGameIncrement(10);

		Assert.Equal(15, fixture.ViewModel.NationalKFactor);
	}

	[Fact]
	public void FadaDefaultTracksTimeUntilKIsCustomized()
	{
		var fixture = new Fixture();
		fixture.ViewModel.NationalFederationId = FederationModel.FadaId;
		fixture.ViewModel.SetGameDuration(15);
		Assert.Null(fixture.ViewModel.NationalKFactor);
		fixture.ViewModel.SetGameIncrement(10);
		Assert.Equal(15, fixture.ViewModel.NationalKFactor);
		fixture.ViewModel.SetGameDuration(90);
		Assert.Equal(30, fixture.ViewModel.NationalKFactor);
		fixture.ViewModel.SetGameIncrement(null);
		Assert.Null(fixture.ViewModel.NationalKFactor);
		fixture.ViewModel.SetGameIncrement(10);
		Assert.Equal(30, fixture.ViewModel.NationalKFactor);
		fixture.ViewModel.SetNationalKFactor(25);
		fixture.ViewModel.SetGameDuration(15);
		Assert.Equal(25, fixture.ViewModel.NationalKFactor);
		fixture.ViewModel.SetNationalKFactor(null);
		fixture.ViewModel.SetGameIncrement(5);
		Assert.Null(fixture.ViewModel.NationalKFactor);
	}

	[Fact]
	public void ChangingFederationClearsKAndOnlyFadaGetsDefault()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetGameDuration(90);
		fixture.ViewModel.SetGameIncrement(0);
		fixture.ViewModel.SetNationalKFactor(25);
		fixture.ViewModel.ChangeNationalFederation(null);
		Assert.Null(fixture.ViewModel.NationalKFactor);
		fixture.ViewModel.ChangeNationalFederation(3);
		Assert.Null(fixture.ViewModel.NationalKFactor);
		fixture.ViewModel.ChangeNationalFederation(FederationModel.FadaId);
		Assert.Equal(30, fixture.ViewModel.NationalKFactor);
	}

	[Fact]
	public void EditingTournamentPreservesSavedKWhenTimeChanges()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(new TournamentModel
		{
			Id = 7,
			NationalFederationId = FederationModel.FadaId,
			NationalKFactor = 20,
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero
		});
		fixture.ViewModel.SetGameDuration(15);
		Assert.Equal(20, fixture.ViewModel.NationalKFactor);
	}

	[Fact]
	public void EditingFadaTournamentWithoutKProposesDefault()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(new TournamentModel
		{
			Id = 7,
			NationalFederationId = FederationModel.FadaId,
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero
		});
		Assert.Equal(30, fixture.ViewModel.NationalKFactor);
	}

	[Fact]
	public async Task CreateSavesAndOpensDetail()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(null);
		fixture.ViewModel.Name = "  Open  ";
		fixture.ViewModel.Location = "  Club  ";
		await fixture.SaveAsync();

		await fixture.Tournaments.Received(1).SaveAsync(Arg.Is<TournamentModel>(item => item.Id == 0 && item.Name == "Open" && item.Location == "Club"));
		Received.InOrder(() =>
		{
			fixture.Navigation.GoBackAsync();
			fixture.Navigation.GoToTournamentDetailAsync(7);
		});
	}

	[Fact]
	public async Task EditSavesAndReturnsWithoutOpeningAnotherDetail()
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(new TournamentModel { Id = 7, Name = "Open" });
		await fixture.SaveAsync();

		await fixture.Tournaments.Received(1).SaveAsync(Arg.Is<TournamentModel>(item => item.Id == 7));
		await fixture.Navigation.Received(1).GoBackAsync();
		await fixture.Navigation.DidNotReceive().GoToTournamentDetailAsync(Arg.Any<uint>());
	}

	[Fact]
	public async Task InvalidControlsAreAllValidatedWithoutSaving()
	{
		var fixture = new Fixture();
		var first = Substitute.For<IValidatableControl>();
		var second = Substitute.For<IValidatableControl>();
		first.ForceValidate().Returns(false);
		second.ForceValidate().Returns(true);
		fixture.ViewModel.SetValidationControls(new List<IValidatableControl> { first, second });
		await fixture.SaveAsync();
		first.Received(1).ForceValidate();
		second.Received(1).ForceValidate();
		await fixture.Tournaments.DidNotReceive().SaveAsync(Arg.Any<TournamentModel>());
	}

	[Theory]
	[InlineData(DbErrorEnum.Duplicate)]
	[InlineData(DbErrorEnum.NotFound)]
	[InlineData(DbErrorEnum.Unknown)]
	public async Task DatabaseErrorsAreReportedWithoutNavigating(DbErrorEnum error)
	{
		var fixture = new Fixture();
		fixture.Tournaments.SaveAsync(Arg.Any<TournamentModel>()).Returns(Task.FromException<uint>(new DbException(error, "failure")));
		await fixture.SaveAsync();
		var expected = error switch
		{
			DbErrorEnum.Duplicate => Text.TournamentDuplicateError,
			DbErrorEnum.NotFound => Text.TournamentNotFoundError,
			_ => Text.TournamentDatabaseError
		};
		await fixture.Alerts.Received(1).ShowToastAsync(expected);
		await fixture.Navigation.DidNotReceive().GoBackAsync();
	}

	[Fact]
	public async Task UnexpectedSaveFailureIsReportedWithoutNavigating()
	{
		var fixture = new Fixture();
		fixture.Tournaments.SaveAsync(Arg.Any<TournamentModel>()).Returns(Task.FromException<uint>(new InvalidOperationException()));
		await fixture.SaveAsync();
		await fixture.Alerts.Received(1).ShowToastAsync(Text.TournamentSaveError);
		await fixture.Navigation.DidNotReceive().GoBackAsync();
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task NavigationFailureReportsThatTournamentWasSaved(bool failBack)
	{
		var fixture = new Fixture();
		fixture.ViewModel.SetData(null);
		if (failBack)
			fixture.Navigation.GoBackAsync().Returns(Task.FromException(new InvalidOperationException()));
		else
			fixture.Navigation.GoToTournamentDetailAsync(7).Returns(Task.FromException(new InvalidOperationException()));
		await fixture.SaveAsync();
		await fixture.Alerts.Received(1).ShowToastAsync(Text.TournamentNavigationError);
		await fixture.Alerts.DidNotReceive().ShowToastAsync(Text.TournamentSaveError);
	}

	private sealed class Fixture
	{
		public Fixture()
		{
			Tournaments = Substitute.For<ITournamentsService>();
			Navigation = Substitute.For<INavigationService>();
			Alerts = Substitute.For<IAlertService>();
			var analyticsService = Substitute.For<IAnalyticsService>();
			Tournaments.SaveAsync(Arg.Any<TournamentModel>()).Returns(7u);
			var services = new ServiceCollection()
				.InitAppLogic("ratings-test.db", string.Empty)
				.AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
				.AddSingleton(analyticsService)
				.AddSingleton(Tournaments)
				.AddSingleton(Navigation)
				.AddSingleton(Alerts)
				.BuildServiceProvider();
			ViewModel = new EditTournamentViewModel(services);
		}

		public ITournamentsService Tournaments { get; }
		public INavigationService Navigation { get; }
		public IAlertService Alerts { get; }
		public EditTournamentViewModel ViewModel { get; }

		public async Task SaveAsync()
		{
			var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			using var subscription = ViewModel.SaveCommand.Execute().Subscribe(_ => { }, completion.SetException, completion.SetResult);
			await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
		}
	}
}
