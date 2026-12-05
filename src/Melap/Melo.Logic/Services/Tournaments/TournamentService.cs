namespace Melo.Logic.Services.Tournaments;

using Melo.Logic.Models;
using Melo.Logic.Services.Database.Models;
using Melo.Logic.Services.Database.Models.Builders;
using Melo.Logic.Services.Database.Repositories;
using Melo.Logic.Services.Downloads;
using Microsoft.Extensions.DependencyInjection;

internal class TournamentService : ITournamentService
{
	private readonly IChessResultsService chessResultsService;
	private readonly IPlayerTournamentRepository playerTournamentRepository;

	public TournamentService(IServiceProvider serviceProvider)
	{
		chessResultsService = serviceProvider.GetRequiredService<IChessResultsService>();
		playerTournamentRepository = serviceProvider.GetRequiredService<IPlayerTournamentRepository>();
	}

	public async Task<PlayerTournamentModel> GetFromLinkAsync(string link, uint profileId, CancellationToken cancellationToken = default)
	{
		var tournament = await chessResultsService.GetAsync(link, cancellationToken);
		tournament.DbProfileId = profileId;

		PlayerTournamentDb tournamentToDb = new PlayerTournamentDbBuilder(tournament).Build();
		var savedTournament = await playerTournamentRepository.SaveOrUpdateAsync(tournamentToDb);

		return PlayerTournamentModel.From(savedTournament);
	}
}