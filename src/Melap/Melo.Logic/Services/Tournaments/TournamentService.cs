namespace Melo.Logic.Services.Tournaments;

using Melo.Logic.Models;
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

		var existing = await playerTournamentRepository.GetForProfileAsync(tournament.ChrTournamentId, profileId);
		if (existing is not null && existing.ChrPlayerNumber != tournament.ChrPlayerNumber)
			throw new PlayerTournamentConflictException(existing, tournament);

		return await playerTournamentRepository.SaveOrUpdateAsync(tournament);
	}

	public Task<PlayerTournamentModel> ReplacePlayerAsync(PlayerTournamentModel replacement, uint existingPlayerTournamentId)
	{
		return playerTournamentRepository.SaveOrUpdateAsync(replacement, existingPlayerTournamentId);
	}

	public async Task<PlayerTournamentModel> UpdatePlayerTournamentAsync(uint dbPlayerTournamentId, uint profileId, CancellationToken cancellationToken = default)
	{
		var localPlayerTournament = await playerTournamentRepository.GetAsync(dbPlayerTournamentId);

		localPlayerTournament.DbProfileId.EnsureNotNull("The player tournament is not associated with a profile.");
		localPlayerTournament.EnsureThat(tournament => tournament.DbProfileId == profileId, "The player is already associated with a different profile.");

		return await GetFromLinkAsync(localPlayerTournament.ChrUrl, profileId, cancellationToken);
	}

	public async Task<List<ResumePlayerTournamentModel>> GetLastQueriesAsync(uint profileId)
	{
		var resumePlayerTournament = await playerTournamentRepository.GetLastQueriesAsync(profileId, 5);

		return resumePlayerTournament;
	}

	public Task<PlayerTournamentModel> GetAsync(uint dbPlayerTournamentId)
	{
		return playerTournamentRepository.GetAsync(dbPlayerTournamentId);
	}

	public Task<List<ResumePlayerTournamentModel>> SearchAsync(string lastName, string firstName, bool includeUnassociated)
	{
		return playerTournamentRepository.SearchAsync(lastName, firstName, includeUnassociated);
	}

	public Task SetTournamentIsFideAsync(uint playerTournamentId, bool? isFide)
	{
		return playerTournamentRepository.SetTournamentIsFideAsync(playerTournamentId, isFide);
	}

	public Task SetTimeControlAsync(uint playerTournamentId, TimeSpan gameDuration, TimeSpan gameIncrement)
	{
		return playerTournamentRepository.SetTimeControlAsync(playerTournamentId, gameDuration, gameIncrement);
	}
}