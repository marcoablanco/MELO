namespace Notelo.Logic.Services.Players;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Repositories;

internal class PlayersService : IPlayersService
{
	private readonly IPlayersRepository repository;

	public PlayersService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<IPlayersRepository>();
	}

	public Task<List<PlayerModel>> SearchAsync(string? name)
	{
		return repository.SearchAsync(name?.Trim());
	}

	public Task<List<PlayerModel>> FindByIdentifierAsync(uint federationId, string identifier)
	{
		identifier.EnsureNotNullOrEmpty();
		return repository.FindByIdentifierAsync(federationId, identifier);
	}

	public Task<List<ResumeTournamentModel>> GetTournamentResumesAsync(uint playerId)
	{
		playerId.EnsureThat(value => value > 0, "A player ID must be positive.");
		return repository.GetTournamentResumesAsync(playerId);
	}

	public Task<List<PlayerRatingHistoryModel>> GetRatingHistoryAsync(uint playerId)
	{
		playerId.EnsureThat(value => value > 0, "A player ID must be positive.");
		return repository.GetRatingHistoryAsync(playerId);
	}

	public async Task<PlayerModel> GetAsync(uint id)
	{
		return await repository.GetAsync(id)
			   ?? throw new KeyNotFoundException($"Player {id} was not found.");
	}

	public async Task<uint> SaveAsync(PlayerModel player)
	{
		player.EnsureNotNull();
		player.Name.EnsureNotNullOrEmpty();
		player.FideKFactor.EnsureThat(value => value >= 0, "The FIDE K factor must be non-negative.");
		player.BirthYear.EnsureThat(value => !value.HasValue || value is >= 0 and <= 9999, "The birth year is invalid.");
		player.Identifiers.EnsureNotNull();
		player.Identifiers.ForEach(identifier =>
		{
			identifier.EnsureNotNull();
			identifier.Identifier.EnsureNotNullOrEmpty();
			identifier.FederationId.EnsureThat(value => value > 0, "An identifier must have a federation.");
		});
		player.Identifiers.Select(identifier => identifier.FederationId)
			.EnsureThat(ids => ids.Distinct().Count() == ids.Count(), "A player can have only one identifier per federation.");
		if (player.Id > 0)
		{
			var existingPlayer = await repository.GetAsync(player.Id)
				?? throw new KeyNotFoundException($"Player {player.Id} was not found.");
			var updatedFederationIds = player.Identifiers.Select(identifier => identifier.FederationId).ToList();
			foreach (var identifier in existingPlayer.Identifiers.Where(identifier =>
						 !updatedFederationIds.Contains(identifier.FederationId)))
			{
				if (await repository.IsIdentifierRequiredAsync(player.Id, identifier.FederationId))
					throw new DbException(DbErrorEnum.InUse,
						$"The federation identifier {identifier.FederationId} is required by an existing tournament.");
			}
		}
		return await repository.SaveAsync(player);
	}

	public Task DeleteAsync(uint id)
	{
		return repository.DeleteAsync(id);
	}
}
