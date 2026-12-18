namespace Notelo.Logic.Services.Tournaments;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Repositories;

internal class RoundResultsWithoutOpponentService : IRoundResultsWithoutOpponentService
{
	private readonly IRoundResultsWithoutOpponentRepository repository;
	private readonly IRoundsService roundsService;

	public RoundResultsWithoutOpponentService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<IRoundResultsWithoutOpponentRepository>();
		roundsService = serviceProvider.GetRequiredService<IRoundsService>();
	}

	public decimal GetSuggestedPoints(RoundResultWithoutOpponentTypeEnum type)
	{
		return type switch
		{
			RoundResultWithoutOpponentTypeEnum.AssignedBye => 1m,
			RoundResultWithoutOpponentTypeEnum.RequestedBye => 0.5m,
			RoundResultWithoutOpponentTypeEnum.Rest or RoundResultWithoutOpponentTypeEnum.NoPoints or RoundResultWithoutOpponentTypeEnum.Forfeit => 0m,
			_ => throw new ArgumentOutOfRangeException(nameof(type))
		};
	}

	public async Task<List<RoundResultWithoutOpponentModel>> GetAllAsync(uint tournamentId, uint roundId)
	{
		await roundsService.GetAsync(tournamentId, roundId);
		return await repository.GetAllAsync(tournamentId, roundId);
	}

	public async Task<uint> SaveAsync(RoundResultWithoutOpponentModel result)
	{
		result.EnsureNotNull();
		result.ParticipationId.EnsureThatIsPositive();
		if (!Enum.IsDefined(result.Type))
			throw new ArgumentException("Invalid result type.");
		if (result.Points < 0)
			throw new ArgumentOutOfRangeException(nameof(result), "Points must be non-negative.");
		if (result.Absent == true && result.WasPlayed != false)
			throw new ArgumentException("An absence requires an unplayed game.");
		if (result.Type == RoundResultWithoutOpponentTypeEnum.NoPoints && result.Points != 0)
			throw new ArgumentException("A round without points must have zero points.");
		if (result.Type == RoundResultWithoutOpponentTypeEnum.Forfeit && (result.Absent != true || result.WasPlayed != false))
			throw new ArgumentException("A forfeit without an opponent requires an absence and an unplayed game.");
		await roundsService.GetAsync(result.TournamentId, result.RoundId);
		return await repository.SaveAsync(result);
	}

	public async Task DeleteAsync(uint tournamentId, uint roundId, uint resultId)
	{
		resultId.EnsureThatIsPositive();
		await roundsService.GetAsync(tournamentId, roundId);
		await repository.DeleteAsync(tournamentId, roundId, resultId);
	}
}
