namespace Notelo.Logic.Services.Database.Repositories;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;

internal class RoundsRepository : IRoundsRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public RoundsRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<List<RoundModel>> GetAllAsync(uint tournamentId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		return await context.Rounds.AsNoTracking()
			.Where(round => round.TournamentId == tournamentId)
			.OrderBy(round => round.Number)
			.Select(round => new RoundModel { Id = round.Id, TournamentId = round.TournamentId, Number = round.Number })
			.ToListAsync();
	}

	public async Task<RoundModel?> GetAsync(uint tournamentId, uint roundId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		return await context.Rounds.AsNoTracking()
			.Where(round => round.TournamentId == tournamentId && round.Id == roundId)
			.Select(round => new RoundModel { Id = round.Id, TournamentId = round.TournamentId, Number = round.Number })
			.SingleOrDefaultAsync();
	}

	public async Task<uint> SaveAsync(RoundModel round)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		RoundDb entity;
		if (round.Id == 0)
		{
			entity = new RoundDb { TournamentId = round.TournamentId };
			context.Rounds.Add(entity);
		}
		else
		{
			entity = await context.Rounds.SingleOrDefaultAsync(item =>
				item.Id == round.Id && item.TournamentId == round.TournamentId)
				?? throw new DbException(DbErrorEnum.NotFound, $"Round {round.Id} was not found.");
		}

		entity.Number = round.Number;
		try
		{
			await context.SaveChangesAsync();
		}
		catch (DbUpdateException exception) when (exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
		{
			throw new DbException(DbErrorEnum.Duplicate, "A round with this number already exists in the tournament.", exception);
		}
		return entity.Id;
	}

	public async Task DeleteAsync(uint tournamentId, uint roundId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var entity = await context.Rounds.SingleOrDefaultAsync(round =>
			round.Id == roundId && round.TournamentId == tournamentId)
			?? throw new DbException(DbErrorEnum.NotFound, $"Round {roundId} was not found.");
		context.Rounds.Remove(entity);
		await context.SaveChangesAsync();
	}
}
