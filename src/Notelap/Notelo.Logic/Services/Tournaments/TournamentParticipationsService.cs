namespace Notelo.Logic.Services.Tournaments;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Ratings;

internal class TournamentParticipationsService : ITournamentParticipationsService
{
	private readonly ITournamentParticipationsRepository repository;
	private readonly ITournamentsService tournamentsService;
	private readonly IPlayersService playersService;
	private readonly TournamentRatingsService tournamentRatingsService;
	private readonly ITournamentRatingsRepository tournamentRatingsRepository;

	public TournamentParticipationsService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<ITournamentParticipationsRepository>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
		tournamentRatingsService = serviceProvider.GetRequiredService<TournamentRatingsService>();
		tournamentRatingsRepository = serviceProvider.GetRequiredService<ITournamentRatingsRepository>();
	}

	public async Task<List<ParticipationModel>> GetAllAsync(uint tournamentId)
	{
		return await tournamentRatingsRepository.CalculateAsync(tournamentId, tournamentRatingsService.CalculateAsync);
	}

	public async Task<ParticipationModel> GetAsync(uint tournamentId, uint? participationId, uint? playerId)
	{
		if (participationId.HasValue)
		{
			var participants = await tournamentRatingsRepository.CalculateAsync(tournamentId, tournamentRatingsService.CalculateAsync);
			return participants.SingleOrDefault(item => item.Id == participationId.Value)
				?? throw new KeyNotFoundException($"Participation {participationId.Value} was not found.");
		}
		await tournamentsService.GetAsync(tournamentId);
		if (playerId.HasValue)
			await playersService.GetAsync(playerId.Value);
		return await repository.CreateAsync(tournamentId, playerId);
	}

	public async Task<uint> SaveAsync(ParticipationModel participation)
	{
		participation.EnsureNotNull();
		participation.TournamentId.EnsureThat(value => value > 0, "A participation must belong to a tournament.");
		participation.PlayerName = participation.PlayerName.Trim();
		participation.PlayerName.EnsureNotNullOrEmpty();
		participation.FideRating.EnsureThat(value => !value.HasValue || value.Value >= 0, "A rating must be non-negative.");
		participation.FadaRating.EnsureThat(value => !value.HasValue || value.Value >= 0, "A rating must be non-negative.");
		participation.FideKFactor.EnsureThat(value => !value.HasValue || value.Value >= 0, "A K factor must be non-negative.");
		participation.FadaKFactor.EnsureThat(value => !value.HasValue || value.Value >= 0, "A K factor must be non-negative.");

		await tournamentsService.GetAsync(participation.TournamentId);
		PlayerModel? player = null;
		if (participation.PlayerId.HasValue)
		{
			player = await playersService.GetAsync(participation.PlayerId.Value);
			participation.PlayerName = player.Name;
			if (await repository.HasPlayerAsync(participation.TournamentId, player.Id,
					participation.Id == 0 ? null : participation.Id))
				throw new DbException(DbErrorEnum.Duplicate, "The player already participates in this tournament.");
		}

		if (player is not null && participation.FideKFactor.HasValue &&
			participation.FideKFactor.Value != player.FideKFactor)
		{
			player.FideKFactor = participation.FideKFactor.Value;
			await playersService.SaveAsync(player);
		}

		return await repository.SaveAsync(participation);
	}

	public Task MakeAnonymousAsync(uint tournamentId, uint participationId)
	{
		return repository.MakeAnonymousAsync(tournamentId, participationId);
	}
}
