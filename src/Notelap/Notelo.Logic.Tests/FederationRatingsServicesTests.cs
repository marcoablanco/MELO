namespace Notelo.Logic.Tests;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.AppConfiguration;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Ratings.Fada;
using Notelo.Logic.Services.Ratings.Fegaxa;
using Notelo.Logic.Services.Ratings.Fide;
using Xunit;

public class FederationRatingsServicesTests
{
	[Fact]
	public void FederationServicesAreRegistered()
	{
		using var services = new ServiceCollection()
			.InitAppLogic("ratings-test.db", string.Empty)
			.BuildServiceProvider();

		Assert.IsType<FadaRatingsService>(services.GetRequiredService<IFadaRatingsService>());
		Assert.IsType<FideRatingsService>(services.GetRequiredService<IFideRatingsService>());
		Assert.IsType<FegaxaRatingsService>(services.GetRequiredService<IFegaxaRatingsService>());
	}

	[Fact]
	public async Task UnimplementedFederationsReportUnsupportedCalculations()
	{
		using var services = new ServiceCollection().BuildServiceProvider();
		var player = new PlayerTournamentModel("Open", nationalRating: 1500);
		var game = new TournamentGameModel(player, 1, "Opponent", GameResultModel.Win, opponentNationalRating: 1500);
		var games = new List<TournamentGameModel> { game };
		IFegaxaRatingsService ratingsService = new FegaxaRatingsService(services);
		await Assert.ThrowsAsync<NotSupportedException>(() => ratingsService.GetVariationAsync(game));
		await Assert.ThrowsAsync<NotSupportedException>(() => ratingsService.GetVariationAsync(games));
	}
}
