namespace Notelo.Logic.Services.Database.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;

internal class RoundResultsWithoutOpponentRepository : IRoundResultsWithoutOpponentRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public RoundResultsWithoutOpponentRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<List<RoundResultWithoutOpponentModel>> GetAllAsync(uint tournamentId, uint roundId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var values = await context.RoundResults.AsNoTracking()
			.Where(result => result.TournamentId == tournamentId && result.RoundId == roundId && result.GameId == null)
			.OrderBy(result => result.Id)
			.ToListAsync();
		return values.Select(result => new RoundResultWithoutOpponentModel
		{
			Id = result.Id, TournamentId = result.TournamentId, RoundId = result.RoundId,
			ParticipationId = result.ParticipationId,
			Type = Enum.Parse<RoundResultWithoutOpponentTypeEnum>(result.ByeType ?? throw new InvalidOperationException("Missing result type.")),
			Points = result.ByePoints ?? throw new InvalidOperationException("Missing result points."),
			Reason = result.ByeReason, WasPlayed = result.ByeWasPlayed, Absent = result.ByeAbsent
		}).ToList();
	}

	public async Task<uint> SaveAsync(RoundResultWithoutOpponentModel result)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		await using var transaction = await context.Database.BeginTransactionAsync();
		if (!await context.Rounds.AnyAsync(round => round.Id == result.RoundId && round.TournamentId == result.TournamentId) ||
			!await context.Participations.AnyAsync(participant => participant.Id == result.ParticipationId && participant.TournamentId == result.TournamentId))
			throw new DbException(DbErrorEnum.NotFound, "Round or participant not found.");
		if (await context.RoundResults.AnyAsync(item => item.RoundId == result.RoundId &&
			item.ParticipationId == result.ParticipationId && item.Id != result.Id))
			throw new DbException(DbErrorEnum.Duplicate, "The participant already has a result in this round.");

		RoundResultDb entity;
		if (result.Id == 0)
		{
			entity = new RoundResultDb { TournamentId = result.TournamentId, RoundId = result.RoundId };
			context.RoundResults.Add(entity);
		}
		else
		{
			entity = await context.RoundResults.SingleOrDefaultAsync(item => item.Id == result.Id &&
				item.RoundId == result.RoundId && item.TournamentId == result.TournamentId && item.GameId == null)
				?? throw new DbException(DbErrorEnum.NotFound, "Result not found.");
		}
		entity.ParticipationId = result.ParticipationId;
		entity.ByeType = result.Type.ToString();
		entity.ByePoints = result.Points;
		entity.ByeReason = string.IsNullOrWhiteSpace(result.Reason) ? null : result.Reason.Trim();
		entity.ByeWasPlayed = result.WasPlayed;
		entity.ByeAbsent = result.Absent;
		entity.FideRatingChange = null;
		entity.FadaRatingChange = null;
		await context.SaveChangesAsync();
		await transaction.CommitAsync();
		return entity.Id;
	}

	public async Task DeleteAsync(uint tournamentId, uint roundId, uint resultId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var entity = await context.RoundResults.SingleOrDefaultAsync(item => item.Id == resultId &&
			item.TournamentId == tournamentId && item.RoundId == roundId && item.GameId == null)
			?? throw new DbException(DbErrorEnum.NotFound, "Result not found.");
		context.RoundResults.Remove(entity);
		await context.SaveChangesAsync();
	}
}
