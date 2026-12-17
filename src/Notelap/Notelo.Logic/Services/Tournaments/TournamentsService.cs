namespace Notelo.Logic.Services.Tournaments;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Players;

internal class TournamentsService : ITournamentsService
{
	private readonly ITournamentsRepository repository;
	private readonly ITournamentParticipationsRepository participationsRepository;
	private readonly IPlayersService playersService;

	public TournamentsService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<ITournamentsRepository>();
		participationsRepository = serviceProvider.GetRequiredService<ITournamentParticipationsRepository>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
	}

	public Task<List<TournamentModel>> SearchAsync(string? name)
	{
		return repository.SearchAsync(name?.Trim());
	}

	public Task<List<FederationModel>> GetNationalFederationsAsync()
	{
		return repository.GetNationalFederationsAsync();
	}

	public Task<List<ResumeTournamentModel>> GetResumesAsync()
	{
		return repository.GetResumesAsync();
	}

	public async Task<TournamentModel> GetAsync(uint id)
	{
		return await repository.GetAsync(id)
			   ?? throw new KeyNotFoundException($"Tournament {id} was not found.");
	}

	public async Task<uint> SaveAsync(TournamentModel tournament)
	{
		tournament.EnsureNotNull();
		tournament.Name.EnsureNotNullOrEmpty();
		tournament.EnsureThat(value => !value.EndDate.HasValue || value.EndDate.Value >= value.StartDate, "The end date must not precede the start date.");
		tournament.GameDuration.EnsureThat(value => value.HasValue, "The time control must have a non-negative duration and increment.");
		tournament.GameDuration.EnsureThat(value => value >= TimeSpan.Zero, "The time control must have a non-negative duration and increment.");
		tournament.GameIncrement.EnsureThat(value => value.HasValue, "The time control must have a non-negative duration and increment.");
		tournament.GameIncrement.EnsureThat(value => value >= TimeSpan.Zero, "The time control must have a non-negative duration and increment.");
		tournament.EnsureThat(value => value.IsFide || value.NationalFederationId.HasValue, "At least one rating system must be selected.");
		tournament.EnsureThat(value => value.NationalFederationId.HasValue || !value.NationalKFactor.HasValue, "A national K factor requires a national federation.");
		tournament.NationalKFactor.EnsureThat(value => value is not < 0, "The national K factor must be non-negative.");

		TournamentModel? existingTournament = null;
		if (tournament.Id > 0)
			existingTournament = await repository.GetAsync(tournament.Id);

		var isAddingFide = existingTournament is not null &&
			tournament.IsFide && !existingTournament.IsFide;
		var isAddingNationalFederation = existingTournament is not null &&
			tournament.NationalFederationId.HasValue &&
			tournament.NationalFederationId != existingTournament?.NationalFederationId;
		if (isAddingFide || isAddingNationalFederation)
			await ValidateParticipantsForNewRatingSystemsAsync(tournament, isAddingFide, isAddingNationalFederation);

		return await repository.SaveAsync(tournament);
	}

	public Task DeleteAsync(uint id)
	{
		return repository.DeleteAsync(id);
	}

	private async Task ValidateParticipantsForNewRatingSystemsAsync(
		TournamentModel tournament, bool isAddingFide, bool isAddingNationalFederation)
	{
		var participants = await participationsRepository.GetAllAsync(tournament.Id);
		foreach (var participation in participants)
		{
			if (isAddingFide && !participation.FideRating.HasValue)
				throw new TournamentRatingSystemException(
					"Every participant needs a FIDE rating before adding the FIDE system.");
			if (isAddingNationalFederation &&
				tournament.NationalFederationId == FederationModel.FadaId &&
				!participation.FadaRating.HasValue)
				throw new TournamentRatingSystemException(
					"Every participant needs a FADA rating before adding the FADA system.");

			if (!participation.PlayerId.HasValue)
				continue;

			var player = await playersService.GetAsync(participation.PlayerId.Value);
			if (isAddingFide && !player.Identifiers.Any(identifier =>
					identifier.FederationId == FederationDb.FideId))
				throw new TournamentRatingSystemException(
					"Every linked player needs a FIDE identifier before adding the FIDE system.");
			if (isAddingNationalFederation && !player.Identifiers.Any(identifier =>
					identifier.FederationId == tournament.NationalFederationId))
				throw new TournamentRatingSystemException(
					"Every linked player needs the national federation identifier before adding the system.");
		}
	}
}