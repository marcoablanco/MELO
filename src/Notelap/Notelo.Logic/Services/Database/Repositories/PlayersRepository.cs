namespace Notelo.Logic.Services.Database.Repositories;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;

internal class PlayersRepository : IPlayersRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public PlayersRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<List<PlayerModel>> SearchAsync(string? name)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var query = context.Players.AsNoTracking();
		if (!name.IsNullOrWhiteSpace())
			query = query.Where(player => player.Name.Contains(name));

		var players = await query.OrderByDescending(player => player.IsFavorite)
								 .ThenBy(player => player.Name)
								 .ThenBy(player => player.Id)
								 .ToListAsync();
		return await AddIdentifiersAsync(context, players);
	}

	public async Task<List<PlayerModel>> FindByIdentifierAsync(uint federationId, string identifier)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var playerIds = await context.PlayerIdentifiers.AsNoTracking()
									 .Where(item => item.FederationId == federationId && item.Identifier == identifier.Trim())
									 .Select(item => item.PlayerId)
									 .ToListAsync();
		var players = await context.Players.AsNoTracking()
								   .Where(player => playerIds.Contains(player.Id))
								   .OrderBy(player => player.Name)
								   .ThenBy(player => player.Id)
								   .ToListAsync();
		return await AddIdentifiersAsync(context, players);
	}

	public async Task<List<ResumeTournamentModel>> GetTournamentResumesAsync(uint playerId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		return await context.Participations.AsNoTracking()
							.Where(participation => participation.PlayerId == playerId)
							.Join(context.Tournaments.AsNoTracking(),
								participation => participation.TournamentId,
								tournament => tournament.Id,
								(_, tournament) => tournament)
							.OrderByDescending(tournament => tournament.StartDate)
							.ThenBy(tournament => tournament.Name)
							.Select(tournament => new ResumeTournamentModel(
								tournament.Id, tournament.Name, tournament.StartDate))
							.ToListAsync();
	}

	public async Task<List<PlayerRatingHistoryModel>> GetRatingHistoryAsync(uint playerId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var entries = await context.Participations.AsNoTracking()
								   .Where(participation => participation.PlayerId == playerId)
								   .Join(context.Tournaments.AsNoTracking(),
									   participation => participation.TournamentId,
									   tournament => tournament.Id,
									   (participation, tournament) => new PlayerRatingHistoryModel(
										   tournament.Id,
										   tournament.Name,
										   tournament.StartDate,
										   participation.FideRating,
										   participation.FadaRating))
								   .ToListAsync();

		return entries.OrderBy(entry => entry.StartDate)
					  .ThenBy(entry => entry.TournamentName)
					  .ThenBy(entry => entry.TournamentId)
					  .ToList();
	}

	public async Task<bool> IsIdentifierRequiredAsync(uint playerId, uint federationId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		return await context.Tournaments.AsNoTracking()
							.AnyAsync(tournament =>
								context.Participations.Any(participation =>
									participation.PlayerId == playerId &&
									participation.TournamentId == tournament.Id) &&
								((federationId == FederationDb.FideId && tournament.IsFide) ||
								 tournament.NationalFederationId == federationId));
	}

	public async Task<PlayerModel?> GetAsync(uint id)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var player = await context.Players.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
		if (player is null)
			return null;

		return (await AddIdentifiersAsync(context, new List<PlayerDb> { player })).Single();
	}

	public async Task<uint> SaveAsync(PlayerModel player)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		await using var transaction = await context.Database.BeginTransactionAsync();
		PlayerDb entity;
		if (player.Id == 0)
		{
			entity = new PlayerDb();
			context.Players.Add(entity);
		}
		else
		{
			entity = await context.Players.FindAsync(player.Id)
					 ?? throw new DbException(DbErrorEnum.NotFound, $"Player {player.Id} was not found.");
		}

		entity.Name = player.Name.Trim();
		entity.BirthYear = player.BirthYear;
		entity.Gender = Normalize(player.Gender);
		entity.Club = Normalize(player.Club);
		entity.FideKFactor = player.FideKFactor;
		entity.IsFavorite = player.IsFavorite;

		try
		{
			await context.SaveChangesAsync();
			var identifiers = await context.PlayerIdentifiers.Where(item => item.PlayerId == entity.Id).ToListAsync();
			context.PlayerIdentifiers.RemoveRange(identifiers);
			foreach (var identifier in player.Identifiers)
			{
				context.PlayerIdentifiers.Add(new PlayerIdentifierDb
											  {
												  PlayerId = entity.Id,
												  FederationId = identifier.FederationId,
												  Identifier = identifier.Identifier.Trim()
											  });
			}

			await context.SaveChangesAsync();
			await transaction.CommitAsync();
		}
		catch (DbUpdateException exception) when (exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
		{
			throw new DbException(DbErrorEnum.Duplicate, "A player can have only one identifier per federation.", exception);
		}

		return entity.Id;
	}

	public async Task DeleteAsync(uint id)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var player = await context.Players.FindAsync(id)
					 ?? throw new DbException(DbErrorEnum.NotFound, $"Player {id} was not found.");
		var participations = await context.Participations.Where(item => item.PlayerId == id).ToListAsync();
		foreach (var participation in participations)
		{
			participation.AnonymousName = player.Name;
			participation.PlayerId = null;
		}

		context.Players.Remove(player);
		await context.SaveChangesAsync();
	}

	private async Task<List<PlayerModel>> AddIdentifiersAsync(ContextDb context, List<PlayerDb> players)
	{
		var playerIds = players.Select(player => player.Id).ToList();
		var identifiers = await context.PlayerIdentifiers.AsNoTracking()
									   .Where(identifier => playerIds.Contains(identifier.PlayerId))
									   .ToListAsync();
		var federationNames = await context.Federations.AsNoTracking()
										   .ToDictionaryAsync(federation => federation.Id, federation => federation.Name);

		return players.Select(player => new PlayerModel
										{
											Id = player.Id,
											Name = player.Name,
											BirthYear = player.BirthYear,
											Gender = player.Gender,
											Club = player.Club,
											FideKFactor = player.FideKFactor,
											IsFavorite = player.IsFavorite,
											Identifiers = identifiers.Where(identifier => identifier.PlayerId == player.Id)
																	 .Select(identifier => new PlayerIdentifierModel
																						   {
																							   FederationId = identifier.FederationId,
																							   Identifier = identifier.Identifier,
																							   FederationName = federationNames[identifier.FederationId]
																						   })
																	 .ToList()
										}).ToList();
	}

	private string? Normalize(string? value)
	{
		return value.IsNullOrWhiteSpace() ? null : value.Trim();
	}
}