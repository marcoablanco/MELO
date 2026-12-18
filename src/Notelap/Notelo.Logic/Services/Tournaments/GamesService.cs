namespace Notelo.Logic.Services.Tournaments;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Repositories;

internal class GamesService : IGamesService
{
	private readonly IGamesRepository repository;
	private readonly IRoundsService roundsService;

	public GamesService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<IGamesRepository>();
		roundsService = serviceProvider.GetRequiredService<IRoundsService>();
	}

	public async Task<List<GameModel>> GetAllAsync(uint tournamentId, uint roundId)
	{
		await roundsService.GetAsync(tournamentId, roundId);
		return await repository.GetAllAsync(tournamentId, roundId);
	}

	public async Task<uint> SaveAsync(GameModel game)
	{
		game.EnsureNotNull();
		game.TournamentId.EnsureThatIsPositive();
		game.RoundId.EnsureThatIsPositive();
		game.FirstParticipationId.EnsureThatIsPositive();
		game.SecondParticipationId.EnsureThatIsPositive();
		if (game.FirstParticipationId == game.SecondParticipationId)
			throw new ArgumentException("A game requires two different participants.");
		if (game.Outcome.HasValue && !Enum.IsDefined(game.Outcome.Value))
			throw new ArgumentException("Invalid outcome.");
		if (game.WasPlayed == true && (game.FirstAbsent == true || game.SecondAbsent == true))
			throw new ArgumentException("A player cannot be absent from a played game.");
		if (game.WasPlayed != false && (game.FirstAbsent == true || game.SecondAbsent == true))
			throw new ArgumentException("An absence requires an unplayed game.");
		if (game.FirstAbsent == true && game.SecondAbsent == true && game.Outcome.HasValue && game.Outcome != MatchOutcomeEnum.BothLose)
			throw new ArgumentException("Both absent players must lose.");
		if (game.FirstAbsent == true && game.SecondAbsent != true && game.Outcome.HasValue && game.Outcome != MatchOutcomeEnum.SecondWin)
			throw new ArgumentException("The absent first player cannot win or draw.");
		if (game.SecondAbsent == true && game.FirstAbsent != true && game.Outcome.HasValue && game.Outcome != MatchOutcomeEnum.FirstWin)
			throw new ArgumentException("The absent second player cannot win or draw.");
		await roundsService.GetAsync(game.TournamentId, game.RoundId);
		return await repository.SaveAsync(game);
	}

	public async Task DeleteAsync(uint tournamentId, uint roundId, uint gameId)
	{
		gameId.EnsureThatIsPositive();
		await roundsService.GetAsync(tournamentId, roundId);
		await repository.DeleteAsync(tournamentId, roundId, gameId);
	}
}
