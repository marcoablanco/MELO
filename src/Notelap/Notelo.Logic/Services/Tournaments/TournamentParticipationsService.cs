namespace Notelo.Logic.Services.Tournaments;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Ratings;

internal class TournamentParticipationsService : ITournamentParticipationsService
{
	private readonly ITournamentParticipationsRepository repository;
	private readonly ITournamentsService tournamentsService;
	private readonly IPlayersService playersService;
	private readonly TournamentRatingsService tournamentRatingsService;

	public TournamentParticipationsService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<ITournamentParticipationsRepository>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
		tournamentRatingsService = serviceProvider.GetRequiredService<TournamentRatingsService>();
	}

	public async Task<List<ParticipationModel>> GetAllAsync(uint tournamentId)
	{
		var tournament = await tournamentsService.GetAsync(tournamentId);
		var participants = await repository.GetAllAsync(tournamentId);
		await tournamentRatingsService.CalculateAsync(tournament, participants);
		return participants;
	}

	public async Task<ParticipationModel> GetAsync(uint tournamentId, uint? participationId, uint? playerId)
	{
		var tournament = await tournamentsService.GetAsync(tournamentId);
		if (participationId.HasValue)
		{
			var participants = await repository.GetAllAsync(tournamentId);
			await tournamentRatingsService.CalculateAsync(tournament, participants);
			return participants.SingleOrDefault(item => item.Id == participationId.Value)
				?? throw new KeyNotFoundException($"Participation {participationId.Value} was not found.");
		}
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

		var tournament = await tournamentsService.GetAsync(participation.TournamentId);
		PlayerModel? player = null;
		if (participation.PlayerId.HasValue)
		{
			player = await playersService.GetAsync(participation.PlayerId.Value);
			participation.PlayerName = player.Name;
			if (tournament.IsFide && !player.Identifiers.Any(identifier =>
					identifier.FederationId == FederationDb.FideId))
				throw new ArgumentException("A FIDE identifier is required for this tournament.");
			if (tournament.NationalFederationId.HasValue && !player.Identifiers.Any(identifier =>
					identifier.FederationId == tournament.NationalFederationId.Value))
				throw new ArgumentException("A national federation identifier is required for this tournament.");
			if (await repository.HasPlayerAsync(participation.TournamentId, player.Id,
					participation.Id == 0 ? null : participation.Id))
				throw new DbException(DbErrorEnum.Duplicate, "The player already participates in this tournament.");
		}

		if (tournament.IsFide && !participation.FideRating.HasValue)
			throw new ArgumentException("A FIDE rating is required for this tournament. Enter 0 if the player has no rating.");
		if (tournament.NationalFederationId == FederationDb.FadaId && !participation.FadaRating.HasValue)
			throw new ArgumentException("A FADA rating is required for this tournament. Enter 0 if the player has no rating.");

		if (player is not null && participation.FideKFactor.HasValue &&
			participation.FideKFactor.Value != player.FideKFactor)
		{
			player.FideKFactor = participation.FideKFactor.Value;
			await playersService.SaveAsync(player);
		}

		if (tournament.NationalFederationId == FederationDb.FadaId &&
			!participation.FadaKFactor.HasValue)
			participation.FadaKFactor = tournament.NationalKFactor;

		return await repository.SaveAsync(participation);
	}

	public Task MakeAnonymousAsync(uint tournamentId, uint participationId)
	{
		return repository.MakeAnonymousAsync(tournamentId, participationId);
	}
}
