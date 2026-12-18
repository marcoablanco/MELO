namespace Notelo.Logic.Services.Tournaments;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Repositories;

internal class TournamentsService : ITournamentsService
{
	private readonly ITournamentsRepository repository;

	public TournamentsService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<ITournamentsRepository>();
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

		return await repository.SaveAsync(tournament);
	}

	public Task DeleteAsync(uint id)
	{
		return repository.DeleteAsync(id);
	}

}