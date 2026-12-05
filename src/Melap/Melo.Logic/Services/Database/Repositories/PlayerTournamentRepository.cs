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


	public async Task<PlayerTournamentDb> GetAsync(uint id)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		return await context.PlayerTournaments
							.AsNoTracking()
							.Include(item => item.Games.OrderBy(game => game.Round))
							.SingleAsync(item => item.Id == id);
	}

	public async Task<PlayerTournamentDb> SaveOrUpdateAsync(PlayerTournamentDb tournamentToDb)
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		PlayerTournamentDb? localTournament;
		if (tournamentToDb.Id != 0)
		{
			localTournament = await context.PlayerTournaments.Include(item => item.Games)
										   .SingleAsync(item => item.Id == tournamentToDb.Id);
		}
		else
		{
			tournamentToDb.ChrTournamentId.EnsureNotNullOrEmpty();
			tournamentToDb.ChrPlayerNumber.EnsureNotNullOrEmpty();
			localTournament = await context.PlayerTournaments.Include(item => item.Games)
										   .SingleOrDefaultAsync(item => item.ChrTournamentId == tournamentToDb.ChrTournamentId
																	 && item.ChrPlayerNumber == tournamentToDb.ChrPlayerNumber);
		}

		if (localTournament.IsNotNull())
			return await UpdateAsync(context, localTournament, tournamentToDb);

		return await CreateAsync(context, tournamentToDb);
	}

	private async Task<PlayerTournamentDb> CreateAsync(ContextDb context, PlayerTournamentDb tournamentToDb)
	{
		context.PlayerTournaments.Add(tournamentToDb);
		await context.SaveChangesAsync();
		tournamentToDb.Games = tournamentToDb.Games.OrderBy(game => game.Round).ToList();
		return tournamentToDb;
	}

	private async Task<PlayerTournamentDb> UpdateAsync(ContextDb context, PlayerTournamentDb localTournament, PlayerTournamentDb tournamentToDb)
	{
		if (localTournament.ProfileId.HasValue && tournamentToDb.ProfileId.HasValue
			&& localTournament.ProfileId != tournamentToDb.ProfileId)
			throw new InvalidOperationException("The player is already associated with a different profile.");

		await using var transaction = await context.Database.BeginTransactionAsync();
		context.TournamentGames.RemoveRange(localTournament.Games);
		await context.SaveChangesAsync();

		localTournament.ProfileId ??= tournamentToDb.ProfileId;
		localTournament.ChrTournamentId = tournamentToDb.ChrTournamentId;
		localTournament.ChrPlayerNumber = tournamentToDb.ChrPlayerNumber;
		localTournament.ChrUrl = tournamentToDb.ChrUrl;
		localTournament.TournamentName = tournamentToDb.TournamentName;
		localTournament.PlayerName = tournamentToDb.PlayerName;
		localTournament.FideRating = tournamentToDb.FideRating;
		localTournament.NationalRating = tournamentToDb.NationalRating;
		localTournament.StartDate = tournamentToDb.StartDate;
		localTournament.EndDate = tournamentToDb.EndDate;
		localTournament.UpdatedAt = tournamentToDb.UpdatedAt;
		localTournament.Games = tournamentToDb.Games.OrderBy(game => game.Round)
											.Select(game => new TournamentGameDb
											{
												Round = game.Round,
												Opponent = game.Opponent,
												Result = game.Result,
												OpponentFideRating = game.OpponentFideRating,
												OpponentNationalRating = game.OpponentNationalRating
											}).ToList();

		await context.SaveChangesAsync();
		await transaction.CommitAsync();
		return localTournament;
	}
}