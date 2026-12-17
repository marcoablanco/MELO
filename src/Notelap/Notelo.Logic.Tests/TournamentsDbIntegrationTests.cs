namespace Notelo.Logic.Tests;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Tournaments;
using NSubstitute;
using DbCommand = System.Data.Common.DbCommand;
using DbDataReader = System.Data.Common.DbDataReader;
using Xunit;

public class TournamentsDbIntegrationTests
{
	[Fact]
	public async Task TournamentResumesSelectOnlyDisplayedFieldsInTournamentOrder()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var interceptor = new CommandCaptureInterceptor();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection)
															  .AddInterceptors(interceptor)
															  .Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Tournaments.AddRange(
				new TournamentDb { Name = "Older", StartDate = new DateOnly(2025, 1, 1), IsFide = true },
				new TournamentDb { Name = "Zeta", StartDate = new DateOnly(2026, 1, 1), IsFide = true },
				new TournamentDb { Name = "Alpha", StartDate = new DateOnly(2026, 1, 1), IsFide = true });
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection()
							 .AddSingleton(factory)
							 .AddSingleton<ITournamentsRepository>(s => new TournamentsRepository(s))
							 .BuildServiceProvider();
		var service = new TournamentsService(services);
		interceptor.Commands.Clear();

		var resumes = await service.GetResumesAsync();

		Assert.Equal(new[] { "Alpha", "Zeta", "Older" }, resumes.Select(item => item.Name));
		Assert.Equal(new DateOnly(2026, 1, 1), resumes[0].StartDate);
		Assert.NotEqual(0u, resumes[0].Id);
		var sql = Assert.Single(interceptor.Commands);
		var projection = sql.Split('\n')[0].Trim();
		Assert.Equal("SELECT \"t\".\"Id\", \"t\".\"Name\", \"t\".\"StartDate\"", projection);
	}

	[Fact]
	public async Task DuplicateKeyIsTranslatedWithoutChangingOtherDatabaseErrors()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection()
							 .AddSingleton(factory)
							 .AddSingleton<ITournamentsRepository>(s => new TournamentsRepository(s))
							 .BuildServiceProvider();
		var service = new TournamentsService(services);
		var tournament = new TournamentModel
		{
			Name = "Open",
			StartDate = new DateOnly(2026, 1, 1),
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero,
			IsFide = true
		};

		await service.SaveAsync(tournament);
		tournament.Name = " OPEN ";
		var duplicate = await Assert.ThrowsAsync<DbException>(() => service.SaveAsync(tournament));
		Assert.Equal(DbErrorEnum.Duplicate, duplicate.Error);
		var updateException = Assert.IsType<DbUpdateException>(duplicate.InnerException);
		var sqliteException = Assert.IsType<SqliteException>(updateException.InnerException);
		Assert.Equal(2067, sqliteException.SqliteExtendedErrorCode);

		tournament.Name = "Árbol";
		var id = await service.SaveAsync(tournament);
		tournament.Name = "árbol";
		duplicate = await Assert.ThrowsAsync<DbException>(() => service.SaveAsync(tournament));
		Assert.Equal(DbErrorEnum.Duplicate, duplicate.Error);
		tournament.Id = id;
		tournament.Name = " open ";
		duplicate = await Assert.ThrowsAsync<DbException>(() => service.SaveAsync(tournament));
		Assert.Equal(DbErrorEnum.Duplicate, duplicate.Error);

		await using (var context = new ContextDb(options))
			await context.Database.ExecuteSqlRawAsync("CREATE TRIGGER TestTournamentFailure BEFORE INSERT ON Tournaments BEGIN SELECT RAISE(ABORT, 'test failure'); END");
		tournament.Id = 0;
		tournament.Name = "Another";
		var otherError = await Assert.ThrowsAsync<DbUpdateException>(() => service.SaveAsync(tournament));
		var otherSqliteError = Assert.IsType<SqliteException>(otherError.InnerException);
		Assert.Equal(1811, otherSqliteError.SqliteExtendedErrorCode);
	}

	[Fact]
	public async Task CreateSearchAndUpdatePreserveTournamentIdentity()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection()
							 .AddSingleton(factory)
							 .AddSingleton<ITournamentsRepository>(s => new TournamentsRepository(s))
							 .BuildServiceProvider();
		var service = new TournamentsService(services);
		var federations = await service.GetNationalFederationsAsync();
		Assert.Equal(new[] { "FADA", "FEGAXA" }, federations.Select(federation => federation.Name));
		await using (var context = new ContextDb(options))
		{
			context.Federations.Add(new FederationDb { Name = "Another federation" });
			await context.SaveChangesAsync();
		}
		Assert.Equal(3, (await service.GetNationalFederationsAsync()).Count);
		var model = new TournamentModel
		{
			Name = "Open",
			StartDate = new DateOnly(2026, 1, 1),
			EndDate = new DateOnly(2026, 1, 2),
			Location = "Club",
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.FromSeconds(30),
			IsFide = true,
			NationalFederationId = FederationDb.FadaId,
			NationalKFactor = 20
		};
		model.Id = await service.SaveAsync(model);
		Assert.NotEqual(0u, model.Id);
		Assert.Equal(model.Id, Assert.Single(await service.SearchAsync("pen")).Id);
		Assert.Empty(await service.SearchAsync("missing"));

		var loaded = await service.GetAsync(model.Id);
		Assert.Equal(model.StartDate, loaded.StartDate);
		Assert.Equal(model.EndDate, loaded.EndDate);
		Assert.Equal(model.Location, loaded.Location);
		Assert.Equal(model.GameDuration, loaded.GameDuration);
		Assert.Equal(model.GameIncrement, loaded.GameIncrement);
		Assert.True(loaded.IsFide);
		Assert.Equal(FederationDb.FadaId, loaded.NationalFederationId);
		Assert.Equal(20, loaded.NationalKFactor);

		await using (var context = new ContextDb(options))
		{
			context.Rounds.Add(new RoundDb { TournamentId = model.Id, Number = 1 });
			await context.SaveChangesAsync();
		}

		loaded.Name = "Updated";
		loaded.EndDate = null;
		loaded.IsFide = false;
		loaded.NationalKFactor = null;
		Assert.Equal(model.Id, await service.SaveAsync(loaded));
		var updated = await service.GetAsync(model.Id);
		Assert.Equal("Updated", updated.Name);
		Assert.Null(updated.EndDate);
		Assert.False(updated.IsFide);
		Assert.Null(updated.NationalKFactor);
		updated.NationalFederationId = FederationDb.FegaxaId;
		updated.NationalKFactor = 30;
		await service.SaveAsync(updated);
		updated = await service.GetAsync(model.Id);
		Assert.Equal(FederationDb.FegaxaId, updated.NationalFederationId);
		Assert.Equal(30, updated.NationalKFactor);
		Assert.Single(await service.SearchAsync(null));
		await using (var context = new ContextDb(options))
			Assert.Equal(model.Id, (await context.Rounds.SingleAsync()).TournamentId);

		loaded.Id = model.Id + 1;
		var missing = await Assert.ThrowsAsync<DbException>(() => service.SaveAsync(loaded));
		Assert.Equal(DbErrorEnum.NotFound, missing.Error);
		await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetAsync(loaded.Id));

		var fadaTournament = new TournamentModel
		{
			Name = "FADA tournament",
			StartDate = new DateOnly(2026, 2, 1),
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero,
			NationalFederationId = FederationDb.FadaId,
			NationalKFactor = 20
		};
		var fadaId = await service.SaveAsync(fadaTournament);
		Assert.Equal(20, (await service.GetAsync(fadaId)).NationalKFactor);
		Assert.Equal(30, (await service.GetAsync(model.Id)).NationalKFactor);
	}

	[Fact]
	public async Task InvalidTournamentIsNotPersisted()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection()
							 .AddSingleton(factory)
							 .AddSingleton<ITournamentsRepository>(s => new TournamentsRepository(s))
							 .BuildServiceProvider();
		var service = new TournamentsService(services);
		var tournament = new TournamentModel
		{
			Name = "Open",
			StartDate = new DateOnly(2026, 1, 2),
			EndDate = new DateOnly(2026, 1, 1),
			GameDuration = TimeSpan.FromMinutes(90),
			GameIncrement = TimeSpan.Zero,
			IsFide = true
		};
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.EndDate = null;
		tournament.IsFide = false;
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.NationalFederationId = FederationDb.FadaId;
		tournament.GameIncrement = null;
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.GameIncrement = TimeSpan.FromSeconds(-1);
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.GameIncrement = TimeSpan.Zero;
		tournament.GameDuration = null;
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.GameDuration = TimeSpan.FromSeconds(-1);
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.GameDuration = TimeSpan.FromMinutes(90);
		tournament.NationalKFactor = -1;
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.NationalKFactor = null;
		tournament.NationalFederationId = null;
		tournament.IsFide = true;
		tournament.NationalKFactor = 15;
		await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveAsync(tournament));
		tournament.NationalKFactor = null;
		tournament.Name = " ";
		await Assert.ThrowsAnyAsync<ArgumentException>(() => service.SaveAsync(tournament));
		Assert.Empty(await service.SearchAsync(null));
	}

	[Fact]
	public async Task DeleteTournamentRemovesTournamentDataButKeepsPlayers()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Players.Add(new PlayerDb { Id = 1, Name = "Ana" });
			context.Tournaments.Add(new TournamentDb { Id = 1, Name = "Open", StartDate = new DateOnly(2026, 1, 1) });
			context.Participations.Add(new ParticipationDb { Id = 1, TournamentId = 1, PlayerId = 1 });
			context.Rounds.Add(new RoundDb { Id = 1, TournamentId = 1, Number = 1 });
			context.Games.Add(new GameDb { Id = 1, RoundId = 1 });
			context.RoundResults.Add(new RoundResultDb
			{
				Id = 1,
				TournamentId = 1,
				RoundId = 1,
				ParticipationId = 1,
				GameId = 1,
				GameSide = GameSideEnum.First
			});
			await context.SaveChangesAsync();
		}

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection()
							 .AddSingleton(factory)
							 .AddSingleton<ITournamentsRepository>(serviceProvider => new TournamentsRepository(serviceProvider))
							 .BuildServiceProvider();
		var service = new TournamentsService(services);

		await service.DeleteAsync(1);

		await using (var context = new ContextDb(options))
		{
			Assert.Empty(await context.Tournaments.ToListAsync());
			Assert.Empty(await context.Participations.ToListAsync());
			Assert.Empty(await context.Rounds.ToListAsync());
			Assert.Empty(await context.Games.ToListAsync());
			Assert.Empty(await context.RoundResults.ToListAsync());
			Assert.Equal("Ana", (await context.Players.SingleAsync()).Name);
		}

		var missing = await Assert.ThrowsAsync<DbException>(() => service.DeleteAsync(1));
		Assert.Equal(DbErrorEnum.NotFound, missing.Error);
	}

	private sealed class CommandCaptureInterceptor : DbCommandInterceptor
	{
		public List<string> Commands { get; } = new();

		public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
			DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
			CancellationToken cancellationToken = default)
		{
			Commands.Add(command.CommandText);
			return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
		}
	}
}
