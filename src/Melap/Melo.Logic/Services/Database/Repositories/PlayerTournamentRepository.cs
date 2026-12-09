namespace Melo.Logic.Services.Database.Repositories;

using Melo.Logic.Services.Database.Models;
using Melo.Logic.Services.Database.Models.Builders;
using Melo.Logic.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

internal class PlayerTournamentRepository : IPlayerTournamentRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public PlayerTournamentRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<PlayerTournamentModel> GetAsync(uint id)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var tournament = await context.PlayerTournaments
									  .AsNoTracking()
									  .Include(item => item.Tournament)
									  .Include(item => item.Games.OrderBy(game => game.Round))
									  .SingleAsync(item => item.Id == id);
		return new PlayerTournamentModelBuilder(tournament).Build();
	}

	public async Task<List<ResumePlayerTournamentModel>> GetLastQueriesAsync(uint profileId, int quantity)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var tournaments = await context.PlayerTournaments
									   .AsNoTracking()
									   .Where(item => item.ProfileId == profileId)
									   .OrderByDescending(item => item.UpdatedAt)
									   .Take(quantity)
									   .Include(item => item.Tournament)
									   .Include(item => item.Games)
									   .ToListAsync();
		return tournaments.Select(pt => ResumePlayerTournamentModel.From(pt.Id,
							  pt.Tournament.TournamentName,
							  pt.PlayerName,
							  pt.StartDate,
							  pt.UpdatedAt,
							  pt.Tournament.IsFide,
							  pt.FideRating,
							  pt.FideRatingChange,
							  pt.NationalRating,
							  pt.Games
								.Select(game => game.NationalRatingChange)
								.ToList()))
						  .ToList();
	}

	public async Task<List<ResumePlayerTournamentModel>> SearchAsync(string name, bool includeUnassociated)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		name = name.Trim();

		var tournaments = await context.PlayerTournaments
									   .AsNoTracking()
									   .Where(pt => includeUnassociated || pt.ProfileId != null)
									   .Where(pt => pt.PlayerName.ToLower().Contains(name.ToLower()))
									   .Include(pt => pt.Tournament)
									   .Include(pt => pt.Games)
									   .ToListAsync();

		return tournaments.Select(pt => ResumePlayerTournamentModel.From(pt.Id,
							  pt.Tournament.TournamentName,
							  pt.PlayerName,
							  pt.StartDate,
							  pt.UpdatedAt,
							  pt.Tournament.IsFide,
							  pt.FideRating,
							  pt.FideRatingChange,
							  pt.NationalRating,
							  pt.Games
								.Select(game => game.NationalRatingChange)
								.ToList()))
						  .ToList();
	}

	public async Task<PlayerTournamentModel?> GetForProfileAsync(string tournamentId, uint profileId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var playerTournament = await context.PlayerTournaments
											.AsNoTracking()
											.Include(item => item.Tournament)
											.Include(item => item.Games)
											.SingleOrDefaultAsync(item => item.ProfileId == profileId && item.Tournament.ChrTournamentId == tournamentId);
		return playerTournament is null ? null : new PlayerTournamentModelBuilder(playerTournament).Build();
	}

	public async Task<PlayerTournamentModel> SaveOrUpdateAsync(PlayerTournamentModel tournament, uint? replacedPlayerTournamentId = null)
	{
		var tournamentToDb = new PlayerTournamentDbBuilder(tournament).Build();
		await using var context = await contextFactory.CreateDbContextAsync();
		await using var transaction = await context.Database.BeginTransactionAsync();

		var tournamentId = tournamentToDb.Tournament.ChrTournamentId;
		var tournamentName = tournamentToDb.Tournament.TournamentName;
		var gameDuration = tournamentToDb.Tournament.GameDuration;
		var gameIncrement = tournamentToDb.Tournament.GameIncrement;
		var existingTournament = await context.Tournaments
											  .SingleOrDefaultAsync(item => item.ChrTournamentId == tournamentId);
		if (existingTournament.IsNotNull())
			tournamentToDb.Tournament = existingTournament;

		PlayerTournamentDb? localTournament;
		if (tournamentToDb.Id != 0)
		{
			localTournament = await context.PlayerTournaments
										   .Include(item => item.Tournament)
										   .Include(item => item.Games)
										   .SingleAsync(item => item.Id == tournamentToDb.Id);
		}
		else
		{
			tournamentToDb.ChrPlayerNumber.EnsureNotNullOrEmpty();
			localTournament = await context.PlayerTournaments
										   .Include(item => item.Tournament)
										   .Include(item => item.Games)
										   .SingleOrDefaultAsync(item => item.Tournament.ChrTournamentId == tournamentId
																		 && item.ChrPlayerNumber == tournamentToDb.ChrPlayerNumber);
		}

		if (localTournament.IsNotNull())
			localTournament.EnsureThat(item => item.Tournament.ChrTournamentId == tournamentId, "The tournament cannot be changed.");
		if (replacedPlayerTournamentId.HasValue)
		{
			var replaced = await context.PlayerTournaments
										.Include(item => item.Tournament)
										.SingleAsync(item => item.Id == replacedPlayerTournamentId.Value);
			replaced.EnsureThat(item => item.ProfileId == tournamentToDb.ProfileId
										&& item.ProfileId.IsNotNull() && item.Tournament.ChrTournamentId == tournamentId
										&& item.ChrPlayerNumber != tournamentToDb.ChrPlayerNumber,
				"The existing player association has changed.");
			if (localTournament.IsNotNull())
				localTournament.EnsureThat(item => item.ProfileId == null || item.ProfileId == tournamentToDb.ProfileId,
					"The player is already associated with a different profile.");
			replaced.ProfileId = null;
			await context.SaveChangesAsync();
		}

		tournamentToDb.Tournament.TournamentName = tournamentName;
		if (gameDuration.HasValue && gameIncrement.HasValue)
		{
			tournamentToDb.Tournament.GameDuration = gameDuration;
			tournamentToDb.Tournament.GameIncrement = gameIncrement;
		}

		PlayerTournamentDb savedTournament;
		if (localTournament.IsNotNull())
			savedTournament = await UpdateAsync(context, localTournament, tournamentToDb);
		else
			savedTournament = await CreateAsync(context, tournamentToDb);
		await transaction.CommitAsync();
		return new PlayerTournamentModelBuilder(savedTournament).Build();
	}

	public async Task SetTournamentIsFideAsync(uint playerTournamentId, bool? isFide)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var playerTournament = await context.PlayerTournaments.Include(item => item.Tournament)
											.SingleAsync(item => item.Id == playerTournamentId);
		playerTournament.Tournament.IsFide = isFide;
		await context.SaveChangesAsync();
	}

	public async Task SetTimeControlAsync(uint playerTournamentId, TimeSpan gameDuration, TimeSpan gameIncrement)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var playerTournament = await context.PlayerTournaments.Include(item => item.Tournament)
											.SingleAsync(item => item.Id == playerTournamentId);
		playerTournament.Tournament.GameDuration = gameDuration;
		playerTournament.Tournament.GameIncrement = gameIncrement;
		await context.SaveChangesAsync();
	}

	public async Task SaveNationalRatingChangesAsync(List<TournamentGameModel> tournamentGameModels)
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		foreach (var tournament in tournamentGameModels)
		{
			var playerTournamentDb = await context.PlayerTournaments
												  .Include(pt => pt.Games)
												  .Where(pt => pt.Id == tournament.PlayerTournament.DbPlayerTournamentId)
												  .SelectMany(pt => pt.Games)
												  .SingleAsync(g => g.Round == tournament.Round);
			playerTournamentDb.NationalRatingChange = tournament.NationalRatingChange;
		}

		await context.SaveChangesAsync();
	}

	private async Task<PlayerTournamentDb> CreateAsync(ContextDb context, PlayerTournamentDb tournamentToDb)
	{
		context.PlayerTournaments.Add(tournamentToDb);
		await context.SaveChangesAsync();
		tournamentToDb.Games = tournamentToDb.Games
											 .OrderBy(game => game.Round)
											 .ToList();
		return tournamentToDb;
	}

	private async Task<PlayerTournamentDb> UpdateAsync(ContextDb context, PlayerTournamentDb localTournament, PlayerTournamentDb tournamentToDb)
	{
		localTournament.EnsureThat(tournament => !tournament.ProfileId.HasValue || !tournamentToDb.ProfileId.HasValue
																				|| tournament.ProfileId == tournamentToDb.ProfileId, "The player is already associated with a different profile.");

		foreach (var game in tournamentToDb.Games)
		{
			var savedGame = localTournament.Games.SingleOrDefault(item => item.Round == game.Round && item.Opponent == game.Opponent);
			if (savedGame.IsNotNull())
			{
				if (localTournament.FideRating == tournamentToDb.FideRating
					&& savedGame.Result == game.Result && savedGame.OpponentFideRating == game.OpponentFideRating)
					game.FideRatingChange ??= savedGame.FideRatingChange;
				if (localTournament.NationalRating == tournamentToDb.NationalRating
					&& savedGame.Result == game.Result && savedGame.OpponentNationalRating == game.OpponentNationalRating)
					game.NationalRatingChange ??= savedGame.NationalRatingChange;
			}
		}

		context.TournamentGames.RemoveRange(localTournament.Games);
		await context.SaveChangesAsync();

		localTournament.ProfileId ??= tournamentToDb.ProfileId;
		localTournament.ChrPlayerNumber = tournamentToDb.ChrPlayerNumber;
		localTournament.ChrUrl = tournamentToDb.ChrUrl;
		localTournament.PlayerName = tournamentToDb.PlayerName;
		localTournament.FideRating = tournamentToDb.FideRating;
		localTournament.NationalRating = tournamentToDb.NationalRating;
		localTournament.FideRatingChange = tournamentToDb.FideRatingChange;
		localTournament.StartDate = tournamentToDb.StartDate;
		localTournament.EndDate = tournamentToDb.EndDate;
		localTournament.Location = tournamentToDb.Location;
		localTournament.UpdatedAt = tournamentToDb.UpdatedAt;
		localTournament.Games = tournamentToDb.Games
											  .OrderBy(game => game.Round)
											  .Select(game => new TournamentGameDb
															  {
																  Round = game.Round,
																  Opponent = game.Opponent,
																  Result = game.Result,
																  OpponentFideRating = game.OpponentFideRating,
																  OpponentNationalRating = game.OpponentNationalRating,
																  FideRatingChange = game.FideRatingChange,
																  NationalRatingChange = game.NationalRatingChange
															  })
											  .ToList();

		await context.SaveChangesAsync();
		return localTournament;
	}
}