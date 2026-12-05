namespace Melo.Logic.Services.Tournaments;

using Melo.Logic.Models;
using Melo.Logic.Services.Database.Models;
using Melo.Logic.Services.Database.Repositories;
using Microsoft.Extensions.DependencyInjection;

internal class PlayerTournamentService : IPlayerTournamentService
{
	private readonly IPlayerTournamentRepository repository;

	public PlayerTournamentService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<IPlayerTournamentRepository>();
	}

	private static PlayerTournamentModel ToModel(PlayerTournamentDb playerTournament)
	{
		return new PlayerTournamentModel(
			playerTournament.Id,
			playerTournament.ProfileId,
			playerTournament.TournamentId,
			playerTournament.Tournament.Name,
			playerTournament.PlayerName,
			playerTournament.Url,
			playerTournament.UpdatedAt);
	}

	public async Task<uint> CreateTournamentAsync(string name, string url, DateTimeOffset updatedAt)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		ArgumentException.ThrowIfNullOrWhiteSpace(url);

		var tournament = await repository.CreateTournamentAsync(name, url, updatedAt);
		return tournament.Id;
	}

	public async Task<PlayerTournamentModel> CreatePlayerTournamentAsync(
		uint profileId, uint tournamentId, string playerName, string url, DateTimeOffset updatedAt)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(playerName);
		ArgumentException.ThrowIfNullOrWhiteSpace(url);

		var playerTournament = await repository.CreatePlayerTournamentAsync(
			profileId, tournamentId, playerName, url, updatedAt);
		return ToModel(playerTournament);
	}

	public async Task<IReadOnlyList<PlayerTournamentModel>> GetRecentAsync(uint profileId, int limit)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);

		var playerTournaments = await repository.GetRecentAsync(profileId, limit);
		return playerTournaments.Select(ToModel)
								 .ToList();
	}

	public async Task<PlayerTournamentModel> GetAsync(uint id)
	{
		var playerTournament = await repository.GetAsync(id);
		return ToModel(playerTournament);
	}
}
