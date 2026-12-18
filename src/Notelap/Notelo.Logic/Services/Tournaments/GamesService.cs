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
		ValidateGame(game, false);
		await roundsService.GetAsync(game.TournamentId, game.RoundId);
		return await repository.SaveAsync(game);
	}

	public async Task<uint> SaveWithAnonymousOpponentAsync(GameModel game, uint personalParticipationId, int? fideRating, int? fadaRating)
	{
		game.EnsureNotNull();
		personalParticipationId.EnsureThatIsPositive();
		fideRating.EnsureThat(value => !value.HasValue || value.Value >= 0, "A rating must be non-negative.");
		fadaRating.EnsureThat(value => !value.HasValue || value.Value >= 0, "A rating must be non-negative.");
		var personalIsFirst = game.FirstParticipationId == personalParticipationId;
		var personalIsSecond = game.SecondParticipationId == personalParticipationId;
		if (personalIsFirst == personalIsSecond)
			throw new ArgumentException("The game must contain the personal participation on exactly one side.");
		var opponentId = personalIsFirst ? game.SecondParticipationId : game.FirstParticipationId;
		if (game.Id == 0 && opponentId != 0)
			throw new ArgumentException("A new game requires a new opponent.");
		ValidateGame(game, opponentId == 0);
		await roundsService.GetAsync(game.TournamentId, game.RoundId);
		return await repository.SaveWithAnonymousOpponentAsync(game, personalParticipationId, fideRating, fadaRating);
	}

	public async Task DeleteAsync(uint tournamentId, uint roundId, uint gameId)
	{
		gameId.EnsureThatIsPositive();
		await roundsService.GetAsync(tournamentId, roundId);
		await repository.DeleteAsync(tournamentId, roundId, gameId);
	}

	private void ValidateGame(GameModel game, bool allowMissingOpponent)
	{
		game.EnsureNotNull();
		game.TournamentId.EnsureThatIsPositive();
		game.RoundId.EnsureThatIsPositive();
		if (!allowMissingOpponent || game.FirstParticipationId != 0)
			game.FirstParticipationId.EnsureThatIsPositive();
		if (!allowMissingOpponent || game.SecondParticipationId != 0)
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
	}
}
