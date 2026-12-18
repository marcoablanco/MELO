namespace Notelo.Logic.Services.Database.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;

internal class TournamentsRepository : ITournamentsRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public TournamentsRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<List<TournamentModel>> SearchAsync(string? name)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var query = context.Tournaments.AsNoTracking();
		if (!name.IsNullOrWhiteSpace())
			query = query.Where(tournament => tournament.Name.Contains(name));

		var tournaments = await query.OrderByDescending(tournament => tournament.StartDate)
									 .ThenBy(tournament => tournament.Name)
									 .ThenBy(tournament => tournament.Id)
									 .ToListAsync();
		return tournaments.Select(tournament => tournament.ToModel()).ToList();
	}

	public async Task<TournamentModel?> GetAsync(uint id)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var tournament = await context.Tournaments.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
		return tournament?.ToModel();
	}

	public async Task<List<ResumeTournamentModel>> GetResumesAsync()
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		return await context.Tournaments.AsNoTracking()
							.OrderByDescending(tournament => tournament.StartDate)
							.ThenBy(tournament => tournament.Name)
							.ThenBy(tournament => tournament.Id)
							.Select(tournament => new ResumeTournamentModel(tournament.Id, tournament.Name, tournament.StartDate))
							.ToListAsync();
	}

	public async Task<List<FederationModel>> GetNationalFederationsAsync()
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var federations = await context.Federations.AsNoTracking().Where(federation => federation.Id != FederationDb.FideId)
									   .OrderBy(federation => federation.Name).ToListAsync();
		return federations.Select(federation => new FederationModel(federation.Id, federation.Name)).ToList();
	}

	public async Task<uint> SaveAsync(TournamentModel tournament)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		await using var transaction = await context.Database.BeginTransactionAsync();
		var values = TournamentDb.FromModel(tournament);
		values.Name = values.Name.Trim();
		TournamentDb entity;
		if (tournament.Id == 0)
		{
			entity = values;
			context.Tournaments.Add(entity);
		}
		else
		{
			entity = await context.Tournaments.FindAsync(tournament.Id)
				?? throw new DbException(DbErrorEnum.NotFound, $"Tournament {tournament.Id} was not found.");
			var clearFideCalculations = entity.IsFide != values.IsFide ||
				entity.StartDate != values.StartDate || entity.GameDuration != values.GameDuration ||
				entity.GameIncrement != values.GameIncrement;
			var clearFadaCalculations = entity.NationalFederationId != values.NationalFederationId ||
				entity.StartDate != values.StartDate || entity.GameDuration != values.GameDuration ||
				entity.GameIncrement != values.GameIncrement || entity.NationalKFactor != values.NationalKFactor;
			if (clearFideCalculations || clearFadaCalculations)
			{
				var results = await context.RoundResults
					.Where(result => result.TournamentId == tournament.Id)
					.ToListAsync();
				foreach (var result in results)
				{
					if (clearFideCalculations)
						result.FideRatingChange = null;
					if (clearFadaCalculations)
						result.FadaRatingChange = null;
				}
			}
			context.Entry(entity).CurrentValues.SetValues(values);
		}

		try
		{
			await context.SaveChangesAsync();
		}
		catch (DbUpdateException exception) when (exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
		{
			throw new DbException(DbErrorEnum.Duplicate, "The tournament conflicts with an existing unique value.", exception);
		}
		await transaction.CommitAsync();
		return entity.Id;
	}

	public async Task DeleteAsync(uint id)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var tournament = await context.Tournaments.FindAsync(id)
			?? throw new DbException(DbErrorEnum.NotFound, $"Tournament {id} was not found.");
		context.Tournaments.Remove(tournament);
		await context.SaveChangesAsync();
	}
}
