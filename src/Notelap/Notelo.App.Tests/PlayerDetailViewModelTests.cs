namespace Notelo.App.Tests;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Notelo.App.Bases;
using Notelo.App.Features.Players.PlayerDetail;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Players;
using NSubstitute;
using Xunit;

public class PlayerDetailViewModelTests
{
	[Fact]
	public async Task LoadDisplaysManualRatingHistoryInChronologicalOrder()
	{
		var playersService = Substitute.For<IPlayersService>();
		playersService.GetAsync(1).Returns(new PlayerModel { Id = 1, Name = "Ana" });
		playersService.GetTournamentResumesAsync(1).Returns(new List<ResumeTournamentModel>());
		playersService.GetRatingHistoryAsync(1).Returns(new List<PlayerRatingHistoryModel>
		{
			new(1, "Earlier", new DateOnly(2026, 1, 1), 1100, 900),
			new(2, "Later", new DateOnly(2026, 2, 1), 1200, null)
		});
		var analyticsService = Substitute.For<IAnalyticsService>();
		var services = new ServiceCollection()
			.AddSingleton<ILogger<BaseViewModel>>(NullLogger<BaseViewModel>.Instance)
			.AddSingleton<IAlertService>(Substitute.For<IAlertService>())
			.AddSingleton<IAnalyticsService>(analyticsService)
			.AddSingleton<INavigationService>(Substitute.For<INavigationService>())
			.AddSingleton<IPlayersService>(playersService)
			.BuildServiceProvider();
		var viewModel = new PlayerDetailViewModel(services);
		viewModel.SetData(1);

		await viewModel.OnAppearingAsync();

		var errorCall = analyticsService.ReceivedCalls().SingleOrDefault(call =>
			call.GetMethodInfo().Name == nameof(IAnalyticsService.SendError));
		Assert.Null(errorCall);
		var earlierIndex = viewModel.RatingHistory.IndexOf("Earlier", StringComparison.Ordinal);
		var laterIndex = viewModel.RatingHistory.IndexOf("Later", StringComparison.Ordinal);
		Assert.True(earlierIndex >= 0, viewModel.RatingHistory);
		Assert.True(laterIndex > earlierIndex);
		Assert.Contains("1100", viewModel.RatingHistory);
		Assert.Contains("900", viewModel.RatingHistory);
		Assert.Contains("1200", viewModel.RatingHistory);
	}
}