namespace Notelo.Logic.Services.Tournaments;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Repositories;

internal class RoundsService : IRoundsService
{
	private readonly IRoundsRepository repository;
	private readonly ITournamentsService tournamentsService;

	public RoundsService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<IRoundsRepository>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
	}

	public async Task<List<RoundModel>> GetAllAsync(uint tournamentId)
	{
		tournamentId.EnsureThatIsPositive();
		await tournamentsService.GetAsync(tournamentId);
		return await repository.GetAllAsync(tournamentId);
	}

	public async Task<RoundModel> GetAsync(uint tournamentId, uint roundId)
	{
		tournamentId.EnsureThatIsPositive();
		roundId.EnsureThatIsPositive();
		return await repository.GetAsync(tournamentId, roundId)
			?? throw new KeyNotFoundException($"Round {roundId} was not found in tournament {tournamentId}.");
	}

	public async Task<uint> SaveAsync(RoundModel round)
	{
		round.EnsureNotNull();
		round.TournamentId.EnsureThatIsPositive();
		round.Number.EnsureThatIsPositive();
		await tournamentsService.GetAsync(round.TournamentId);
		return await repository.SaveAsync(round);
	}

	public Task DeleteAsync(uint tournamentId, uint roundId)
	{
		tournamentId.EnsureThatIsPositive();
		roundId.EnsureThatIsPositive();
		return repository.DeleteAsync(tournamentId, roundId);
	}
}
