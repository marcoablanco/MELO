namespace Melo.Logic.Services.Database.Repositories;

using Melo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

internal class PlayerTournamentRepository : IPlayerTournamentRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public PlayerTournamentRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<TournamentDb> CreateTournamentAsync(string name, string url, DateTimeOffset updatedAt)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var tournament = new TournamentDb(name, url, updatedAt);

		context.Tournaments.Add(tournament);
		await context.SaveChangesAsync();

		return tournament;
	}

	public async Task<PlayerTournamentDb> CreatePlayerTournamentAsync(
		uint profileId, uint tournamentId, string playerName, string url, DateTimeOffset updatedAt)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var playerTournament = new PlayerTournamentDb(profileId, tournamentId, playerName, url, updatedAt);

		context.PlayerTournaments.Add(playerTournament);
		await context.SaveChangesAsync();
		await context.Entry(playerTournament).Reference(item => item.Tournament).LoadAsync();

		return playerTournament;
	}

	public async Task<List<PlayerTournamentDb>> GetRecentAsync(uint profileId, int limit)
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		return await context.PlayerTournaments
							.AsNoTracking()
							.Where(item => item.ProfileId == profileId)
							.Include(item => item.Tournament)
							.OrderByDescending(item => item.UpdatedAt)
							.ThenByDescending(item => item.Id)
							.Take(limit)
							.ToListAsync();
	}

	public async Task<PlayerTournamentDb> GetAsync(uint id)
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		return await context.PlayerTournaments
							.AsNoTracking()
							.Include(item => item.Tournament)
							.SingleAsync(item => item.Id == id);
	}
}
