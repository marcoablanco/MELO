namespace Notelo.App.Tests;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.Rounds;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using Xunit;

public class RoundsViewModelTests
{
	[Fact]
	public async Task CreateAndEditUseTheSameRoundAfterSave()
	{
		var fixture = new Fixture();
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.NumberText = "1";
		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>()).Returns(42u);

		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		fixture.ViewModel.NumberText = "2";
		await ExecuteAsync(fixture.ViewModel.SaveCommand);

		await fixture.RoundsService.Received(1).SaveAsync(Arg.Is<RoundModel>(round =>
			round.Id == 0 && round.TournamentId == 7 && round.Number == 1));
		await fixture.RoundsService.Received(1).SaveAsync(Arg.Is<RoundModel>(round =>
			round.Id == 42 && round.TournamentId == 7 && round.Number == 2));
	}

	[Fact]
	public async Task FailedReloadPreventsWritesUntilRetrySucceeds()
	{
		var fixture = new Fixture();
		fixture.RoundsService.GetAllAsync(7).Returns(
			Task.FromException<List<RoundModel>>(new InvalidOperationException()),
			Task.FromResult(new List<RoundModel>()));
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.NumberText = "1";
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.RoundsService.DidNotReceive().SaveAsync(Arg.Any<RoundModel>());
		await fixture.Alerts.Received().ShowToastAsync(Text.RoundsLoadError);

		await ExecuteAsync(fixture.ViewModel.RetryCommand);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.RoundsService.Received(1).SaveAsync(Arg.Any<RoundModel>());
	}

	[Fact]
	public async Task RetryAfterSavedRoundFailsToReloadDoesNotCreateAnotherRound()
	{
		var fixture = new Fixture();
		fixture.RoundsService.GetAllAsync(7).Returns(
			Task.FromResult(new List<RoundModel>()),
			Task.FromException<List<RoundModel>>(new InvalidOperationException()),
			Task.FromResult(new List<RoundModel> { new() { Id = 42, TournamentId = 7, Number = 1 } }));
		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>()).Returns(42u);
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.NumberText = "1";
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		Assert.False(fixture.ViewModel.IsLoaded);
		await ExecuteAsync(fixture.ViewModel.RetryCommand);
		await ExecuteAsync(fixture.ViewModel.SaveCommand);

		await fixture.RoundsService.Received(1).SaveAsync(Arg.Is<RoundModel>(round => round.Id == 0));
		await fixture.RoundsService.Received(1).SaveAsync(Arg.Is<RoundModel>(round => round.Id == 42));
	}

	[Fact]
	public async Task InvalidAndDuplicateNumbersAreReported()
	{
		var fixture = new Fixture();
		await fixture.ViewModel.OnAppearingAsync();
		fixture.ViewModel.NumberText = "0";
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.Alerts.Received(1).ShowToastAsync(Text.InvalidRoundNumber);
		await fixture.RoundsService.DidNotReceive().SaveAsync(Arg.Any<RoundModel>());

		fixture.RoundsService.SaveAsync(Arg.Any<RoundModel>())
			.Returns(Task.FromException<uint>(new DbException(DbErrorEnum.Duplicate, "duplicate")));
		fixture.ViewModel.NumberText = "1";
		await ExecuteAsync(fixture.ViewModel.SaveCommand);
		await fixture.Alerts.Received(1).ShowToastAsync(Text.DuplicateRoundNumber);
		Assert.False(fixture.ViewModel.IsEditing);
	}

	[Fact]
	public async Task DeleteRequiresConfirmationAndUsesSelectedRoundId()
	{
		var fixture = new Fixture();
		fixture.RoundsService.GetAllAsync(7).Returns(new List<RoundModel>
		{
			new() { Id = 42, TournamentId = 7, Number = 1 }
		});
		await fixture.ViewModel.OnAppearingAsync();
		await ExecuteAsync(fixture.ViewModel.SelectCommand, 42);
		fixture.Alerts.ShowConfirmationAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
			.Returns(false, true);

		await ExecuteAsync(fixture.ViewModel.DeleteCommand);
		await fixture.RoundsService.DidNotReceive().DeleteAsync(Arg.Any<uint>(), Arg.Any<uint>());
		await ExecuteAsync(fixture.ViewModel.DeleteCommand);
		await fixture.RoundsService.Received(1).DeleteAsync(7, 42);
		Assert.False(fixture.ViewModel.IsEditing);
	}

	private async Task ExecuteAsync(ReactiveCommand<RxVoid, RxVoid> command)
	{
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var subscription = command.Execute().Subscribe(_ => { }, completion.SetException, completion.SetResult);
		await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
	}

	private async Task ExecuteAsync(ReactiveCommand<uint, RxVoid> command, uint value)
	{
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var subscription = command.Execute(value).Subscribe(_ => { }, completion.SetException, completion.SetResult);
		await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
	}

	private sealed class Fixture
	{
		public Fixture()
		{
			RoundsService = Substitute.For<IRoundsService>();
			Alerts = Substitute.For<IAlertService>();
			RoundsService.GetAllAsync(7).Returns(new List<RoundModel>());
			var services = new ServiceCollection()
				.AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
				.AddSingleton(Substitute.For<IAnalyticsService>())
				.AddSingleton(RoundsService)
				.AddSingleton(Alerts)
				.AddSingleton(Substitute.For<INavigationService>())
				.BuildServiceProvider();
			ViewModel = new RoundsViewModel(services);
			ViewModel.SetData(7);
		}

		public IRoundsService RoundsService { get; }
		public IAlertService Alerts { get; }
		public RoundsViewModel ViewModel { get; }
	}
}
