namespace Notelo.Logic.Tests;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using Xunit;

public class RoundsDbIntegrationTests
{
	[Fact]
	public async Task RejectsMissingRoundAndNonPositiveIdentifiers()
	{
		using var services = new ServiceCollection()
			.AddSingleton(Substitute.For<IDbContextFactory<ContextDb>>())
			.AddSingleton<IRoundsRepository, RoundsRepository>()
			.AddSingleton(Substitute.For<ITournamentsService>())
			.BuildServiceProvider();
		var roundsService = new RoundsService(services);

		Assert.Equal("round", (await Assert.ThrowsAsync<ArgumentNullException>(() => roundsService.SaveAsync(null!))).ParamName);
		Assert.Equal("tournamentId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => roundsService.GetAllAsync(0))).ParamName);
		Assert.Equal("tournamentId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => roundsService.GetAsync(0, 1))).ParamName);
		Assert.Equal("roundId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => roundsService.GetAsync(1, 0))).ParamName);
		Assert.Equal("round.TournamentId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => roundsService.SaveAsync(new RoundModel { Number = 1 }))).ParamName);
		Assert.Equal("round.Number", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => roundsService.SaveAsync(new RoundModel { TournamentId = 1, Number = -1 }))).ParamName);
		Assert.Equal("tournamentId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => roundsService.DeleteAsync(0, 1))).ParamName);
		Assert.Equal("roundId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => roundsService.DeleteAsync(1, 0))).ParamName);
	}

	[Fact]
	public async Task RoundsAreScopedOrderedAndCanBeRenumbered()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		uint tournamentId;
		uint otherTournamentId;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			var first = new TournamentDb { Name = "Open", StartDate = new DateOnly(2026, 1, 1), IsFide = true };
			var second = new TournamentDb { Name = "Other", StartDate = new DateOnly(2026, 1, 1), IsFide = true };
			context.Tournaments.AddRange(first, second);
			await context.SaveChangesAsync();
			tournamentId = first.Id;
			otherTournamentId = second.Id;
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromResult(new ContextDb(options)));
		var tournamentsService = Substitute.For<ITournamentsService>();
		tournamentsService.GetAsync(Arg.Any<uint>()).Returns(call =>
			new TournamentModel { Id = call.Arg<uint>() });
		using var services = new ServiceCollection()
			.AddSingleton(factory)
			.AddSingleton<IRoundsRepository, RoundsRepository>()
			.AddSingleton(tournamentsService)
			.BuildServiceProvider();
		var roundsService = new RoundsService(services);

		var round = new RoundModel { TournamentId = tournamentId, Number = 3 };
		round.Id = await roundsService.SaveAsync(round);
		await roundsService.SaveAsync(new RoundModel { TournamentId = tournamentId, Number = 1 });
		await roundsService.SaveAsync(new RoundModel { TournamentId = otherTournamentId, Number = 3 });
		Assert.Equal(new[] { 1, 3 }, (await roundsService.GetAllAsync(tournamentId)).Select(item => item.Number));
		Assert.Single(await roundsService.GetAllAsync(otherTournamentId));
		Assert.Equal(3, (await roundsService.GetAsync(tournamentId, round.Id)).Number);
		await Assert.ThrowsAsync<KeyNotFoundException>(() => roundsService.GetAsync(otherTournamentId, round.Id));
		await Assert.ThrowsAsync<DbException>(() => roundsService.SaveAsync(new RoundModel
		{
			Id = round.Id,
			TournamentId = otherTournamentId,
			Number = 4
		}));
		Assert.Equal(3, (await roundsService.GetAsync(tournamentId, round.Id)).Number);

		round.Number = 2;
		await roundsService.SaveAsync(round);
		Assert.Equal(new[] { 1, 2 }, (await roundsService.GetAllAsync(tournamentId)).Select(item => item.Number));
		var duplicate = await Assert.ThrowsAsync<DbException>(() =>
			roundsService.SaveAsync(new RoundModel { TournamentId = tournamentId, Number = 2 }));
		Assert.Equal(DbErrorEnum.Duplicate, duplicate.Error);
		round.Number = 0;
		await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => roundsService.SaveAsync(round));
		Assert.Equal(2, (await roundsService.GetAsync(tournamentId, round.Id)).Number);
		await using (var context = new ContextDb(options))
		{
			var participation = new ParticipationDb { TournamentId = tournamentId, AnonymousName = "Player" };
			var game = new GameDb { RoundId = round.Id };
			context.Participations.Add(participation);
			context.Games.Add(game);
			await context.SaveChangesAsync();
			context.RoundResults.Add(new RoundResultDb
			{
				TournamentId = tournamentId,
				RoundId = round.Id,
				ParticipationId = participation.Id,
				GameId = game.Id,
				GameSide = GameSideEnum.First,
				FideRatingChange = 5
			});
			await context.SaveChangesAsync();
		}
		await Assert.ThrowsAsync<DbException>(() => roundsService.DeleteAsync(otherTournamentId, round.Id));
		await roundsService.DeleteAsync(tournamentId, round.Id);
		await Assert.ThrowsAsync<KeyNotFoundException>(() => roundsService.GetAsync(tournamentId, round.Id));
		await using (var context = new ContextDb(options))
		{
			Assert.Empty(await context.Games.ToListAsync());
			Assert.Empty(await context.RoundResults.ToListAsync());
			Assert.Single(await context.Participations.ToListAsync());
		}
		Assert.Single(await roundsService.GetAllAsync(tournamentId));
		Assert.Single(await roundsService.GetAllAsync(otherTournamentId));
	}
}
