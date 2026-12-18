namespace Notelo.Logic.Services.Database.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;

internal class TournamentParticipationsRepository : ITournamentParticipationsRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public TournamentParticipationsRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<List<ParticipationModel>> GetAllAsync(uint tournamentId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var values = await context.Participations.AsNoTracking()
							  .Where(item => item.TournamentId == tournamentId)
							  .OrderBy(item => item.PlayerId == null)
							  .ThenBy(item => item.Id)
							  .ToListAsync();
		var models = await ToModelsAsync(context, values);
		return models.OrderBy(item => item.PlayerName).ThenBy(item => item.Id).ToList();
	}

	public async Task<ParticipationModel?> GetAsync(uint tournamentId, uint participationId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var value = await context.Participations.AsNoTracking()
							 .SingleOrDefaultAsync(item => item.TournamentId == tournamentId && item.Id == participationId);
		if (value is null)
			return null;
		return (await ToModelsAsync(context, new List<ParticipationDb> { value })).Single();
	}

	public async Task<ParticipationModel> CreateAsync(uint tournamentId, uint? playerId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var tournament = await context.Tournaments.AsNoTracking().SingleOrDefaultAsync(item => item.Id == tournamentId)
			?? throw new DbException(DbErrorEnum.NotFound, $"Tournament {tournamentId} was not found.");
		var model = new ParticipationModel
		{
			TournamentId = tournamentId,
			PlayerId = playerId
		};

		if (playerId.HasValue)
		{
			var player = await context.Players.AsNoTracking().SingleOrDefaultAsync(item => item.Id == playerId.Value)
				?? throw new DbException(DbErrorEnum.NotFound, $"Player {playerId.Value} was not found.");
			model.PlayerName = player.Name;
			model.Club = player.Club;
			model.FideKFactor = player.FideKFactor;
			var previousValues = await context.Participations.AsNoTracking()
										.Join(context.Tournaments.AsNoTracking(),
											  participation => participation.TournamentId,
											  previousTournament => previousTournament.Id,
											  (participation, previousTournament) => new { participation, previousTournament })
										.Where(item => item.participation.PlayerId == playerId &&
													   item.participation.TournamentId != tournamentId &&
													   item.previousTournament.StartDate <= tournament.StartDate)
										.OrderByDescending(item => item.previousTournament.StartDate)
										.ThenByDescending(item => item.previousTournament.Id)
										.Select(item => new
										{
											item.previousTournament.NationalFederationId,
											item.participation.FideRating,
											item.participation.FadaRating,
											item.participation.FideKFactor,
											item.participation.FadaKFactor
										})
										.FirstOrDefaultAsync();
			if (previousValues is not null)
			{
				model.FideRating = previousValues.FideRating;
				if (tournament.NationalFederationId == previousValues.NationalFederationId)
				{
					model.FadaRating = previousValues.FadaRating;
					model.FadaKFactor = previousValues.FadaKFactor;
				}
			}
		}

		if (!model.FadaKFactor.HasValue && tournament.NationalFederationId == FederationDb.FadaId)
			model.FadaKFactor = tournament.NationalKFactor;

		return model;
	}

	public async Task<bool> HasPlayerAsync(uint tournamentId, uint playerId, uint? excludeParticipationId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		return await context.Participations.AsNoTracking()
						  .AnyAsync(item => item.TournamentId == tournamentId &&
											item.PlayerId == playerId &&
											(!excludeParticipationId.HasValue || item.Id != excludeParticipationId.Value));
	}

	public async Task<uint> SaveAsync(ParticipationModel participation)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var value = participation.Id == 0
			? new ParticipationDb()
			: await context.Participations.SingleOrDefaultAsync(item =>
				  item.Id == participation.Id && item.TournamentId == participation.TournamentId)
			  ?? throw new DbException(DbErrorEnum.NotFound, $"Participation {participation.Id} was not found.");

		if (participation.Id != 0)
		{
			var fideRatingChanged = value.FideRating != participation.FideRating;
			var fadaRatingChanged = value.FadaRating != participation.FadaRating;
			var fideKChanged = value.FideKFactor != participation.FideKFactor;
			var fadaKChanged = value.FadaKFactor != participation.FadaKFactor;
			if (fideRatingChanged || fadaRatingChanged || fideKChanged || fadaKChanged)
			{
				var gameIds = await context.RoundResults
					.Where(result => result.ParticipationId == participation.Id && result.TournamentId == participation.TournamentId && result.GameId.HasValue)
					.Select(result => result.GameId!.Value)
					.ToListAsync();
				var results = await context.RoundResults
					.Where(result => result.TournamentId == participation.TournamentId &&
						(result.ParticipationId == participation.Id || (result.GameId.HasValue && gameIds.Contains(result.GameId.Value))))
					.ToListAsync();
				foreach (var result in results)
				{
					if (fideRatingChanged || (fideKChanged && result.ParticipationId == participation.Id))
						result.FideRatingChange = null;
					if (fadaRatingChanged || fideRatingChanged || (fadaKChanged && result.ParticipationId == participation.Id))
						result.FadaRatingChange = null;
				}
			}
		}

		value.TournamentId = participation.TournamentId;
		value.PlayerId = participation.PlayerId;
		value.AnonymousName = participation.PlayerId.HasValue ? null : Normalize(participation.PlayerName);
		value.Club = Normalize(participation.Club);
		value.FideRating = participation.FideRating;
		value.FadaRating = participation.FadaRating;
		value.FideKFactor = participation.FideKFactor;
		value.FadaKFactor = participation.FadaKFactor;

		if (participation.Id == 0)
			context.Participations.Add(value);

		await context.SaveChangesAsync();
		return value.Id;
	}

	public async Task MakeAnonymousAsync(uint tournamentId, uint participationId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var participation = await context.Participations.SingleOrDefaultAsync(item =>
				item.Id == participationId && item.TournamentId == tournamentId)
			?? throw new DbException(DbErrorEnum.NotFound, $"Participation {participationId} was not found.");
		if (participation.PlayerId.HasValue)
		{
			var player = await context.Players.AsNoTracking().SingleOrDefaultAsync(item => item.Id == participation.PlayerId.Value)
				?? throw new DbException(DbErrorEnum.NotFound, $"Player {participation.PlayerId.Value} was not found.");
			participation.AnonymousName = player.Name;
			participation.PlayerId = null;
			await context.SaveChangesAsync();
		}
	}

	private async Task<List<ParticipationModel>> ToModelsAsync(ContextDb context, List<ParticipationDb> values)
	{
		var playerIds = values.Where(item => item.PlayerId.HasValue).Select(item => item.PlayerId!.Value).Distinct().ToList();
		var players = await context.Players.AsNoTracking()
							  .Where(player => playerIds.Contains(player.Id))
							  .ToDictionaryAsync(player => player.Id, player => player.Name);
		var ids = values.Select(item => item.Id).ToList();
		var roundResults = await context.RoundResults.AsNoTracking()
									 .Where(result => ids.Contains(result.ParticipationId))
									 .ToListAsync();
		var results = roundResults.GroupBy(result => result.ParticipationId)
							.ToDictionary(group => group.Key, group => (
								Fide: group.Any(result => result.FideRatingChange.HasValue)
									? group.Sum(result => result.FideRatingChange)
									: null,
								Fada: group.Any(result => result.FadaRatingChange.HasValue)
									? group.Sum(result => result.FadaRatingChange)
									: null));

		return values.Select(value => new ParticipationModel
		{
			Id = value.Id,
			TournamentId = value.TournamentId,
			PlayerId = value.PlayerId,
			PlayerName = value.PlayerId.HasValue && players.TryGetValue(value.PlayerId.Value, out var name)
				? name
				: value.AnonymousName ?? string.Empty,
			Club = value.Club,
			FideRating = value.FideRating,
			FadaRating = value.FadaRating,
			FideKFactor = value.FideKFactor,
			FadaKFactor = value.FadaKFactor,
			FideRatingChange = results.TryGetValue(value.Id, out var changes) ? changes.Fide : null,
			FadaRatingChange = results.TryGetValue(value.Id, out changes) ? changes.Fada : null
		}).ToList();
	}

	private string? Normalize(string? value)
	{
		return value.IsNullOrWhiteSpace() ? null : value.Trim();
	}
}
