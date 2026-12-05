namespace Melo.Logic.Tests;

using Melo.Logic.Services.Database;
using Melo.Logic.Services.Database.Models;
using Melo.Logic.Services.Database.Repositories;
using Melo.Logic.Services.Profiles;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

public class ProfileDbIntegrationTests : BaseService
{
    [Fact]
    public async Task ProfilesArePersistedWithGeneratedIds()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ContextDb>()
            .UseSqlite(connection)
            .Options;

        await using (var context = new ContextDb(options))
        {
            await context.Database.MigrateAsync();
            context.Profiles.Add(new ProfileDb("Alex"));
            context.Profiles.Add(new ProfileDb("Sam"));
            await context.SaveChangesAsync();
        }

        await using (var context = new ContextDb(options))
        {
            var profiles = await context.Profiles
                                        .OrderBy(profile => profile.Id)
                                        .ToListAsync();

            Assert.Equal(2, profiles.Count);
            Assert.True(profiles[0].Id > 0);
            Assert.True(profiles[1].Id > profiles[0].Id);
            Assert.Equal("Alex", profiles[0].Name);
            Assert.Equal("Sam", profiles[1].Name);
        }
    }

    [Fact]
    public async Task MigrationPreservesExistingProfilesAndDefaultsToNoActiveProfile()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ContextDb>()
            .UseSqlite(connection)
            .Options;

        await using var context = new ContextDb(options);
        await context.GetService<IMigrator>()
                     .MigrateAsync("20261202231206_InitialProfiles");
        await context.Database.ExecuteSqlRawAsync("INSERT INTO Profiles (Name) VALUES ('Alex'), ('Sam')");

        await context.GetService<IMigrator>()
                     .MigrateAsync("20261204162107_AddActiveProfile");

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Name, IsActive FROM Profiles ORDER BY Id";
        await using var reader = await command.ExecuteReaderAsync();

        Assert.True(await reader.ReadAsync());
        Assert.Equal("Alex", reader.GetString(0));
        Assert.False(reader.GetBoolean(1));
        Assert.True(await reader.ReadAsync());
        Assert.Equal("Sam", reader.GetString(0));
        Assert.False(reader.GetBoolean(1));
        Assert.False(await reader.ReadAsync());
    }

    [Fact]
    public async Task DatabaseRejectsMoreThanOneActiveProfile()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ContextDb>()
            .UseSqlite(connection)
            .Options;

        await using var context = new ContextDb(options);
        await context.Database.MigrateAsync();
        context.Profiles.AddRange(new ProfileDb("Alex") { IsActive = true }, new ProfileDb("Sam"));
        await context.SaveChangesAsync();
        context.Profiles.Add(new ProfileDb("Taylor") { IsActive = true });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task DatabaseRequiresProfileCreationDate()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ContextDb>()
            .UseSqlite(connection)
            .Options;

        await using var context = new ContextDb(options);
        await context.Database.MigrateAsync();

        await Assert.ThrowsAsync<SqliteException>(() =>
            context.Database.ExecuteSqlRawAsync("INSERT INTO Profiles (Name, IsActive) VALUES ('Alex', 0)"));
    }

    [Fact]
    public async Task RepositoryCreatesListsAndRenamesProfiles()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ContextDb>()
            .UseSqlite(connection)
            .Options;

        await using (var context = new ContextDb(options))
            await context.Database.MigrateAsync();

        var factory = Substitute.For<IDbContextFactory<ContextDb>>();
        factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromResult(new ContextDb(options)));
        using var services = new ServiceCollection()
            .AddSingleton(factory)
            .AddSingleton<IProfileRepository, ProfileRepository>()
            .AddSingleton<IProfileService, ProfileService>()
            .BuildServiceProvider();
        var service = services.GetRequiredService<IProfileService>();

        Assert.Empty(await service.GetAllAsync());

        var beforeCreation = DateTimeOffset.UtcNow;
        var profile = await service.CreateAsync("Alex");
        var afterCreation = DateTimeOffset.UtcNow;

        Assert.True(profile.Id > 0);
        Assert.False(profile.IsActive);
        Assert.InRange(profile.CreatedAt, beforeCreation, afterCreation);

        var loaded = await service.GetProfileAsync(profile.Id);
        Assert.Equal(profile.Id, loaded.Id);
        Assert.Equal("Alex", loaded.Name);

        await service.RenameAsync(profile.Id, "Sam");
        var saved = Assert.Single(await service.GetAllAsync());
        Assert.Equal(profile.Id, saved.Id);
        Assert.Equal("Sam", saved.Name);
        Assert.Equal(profile.CreatedAt, saved.CreatedAt);

        Assert.Null(await service.GetActiveAsync());
        await service.SetActiveAsync(profile.Id);
        var active = await service.GetActiveAsync();
        Assert.NotNull(active);
        Assert.Equal(profile.Id, active.Id);
        Assert.Equal(profile.CreatedAt, active.CreatedAt);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(" "));
        await Assert.ThrowsAsync<ArgumentException>(() => service.RenameAsync(profile.Id, " "));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RenameAsync(uint.MaxValue, "Taylor"));
        Assert.Equal("Sam", Assert.Single(await service.GetAllAsync()).Name);
    }

    [Fact]
    public async Task GetActiveReturnsOnlyTheSelectedProfile()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ContextDb>()
            .UseSqlite(connection)
            .Options;

        await using (var context = new ContextDb(options))
        {
            await context.Database.MigrateAsync();
            context.Profiles.Add(new ProfileDb("Alex"));
            await context.SaveChangesAsync();
        }

        var factory = Substitute.For<IDbContextFactory<ContextDb>>();
        factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromResult(new ContextDb(options)));
        using var services = new ServiceCollection()
            .AddSingleton(factory)
            .BuildServiceProvider();
        var repository = new ProfileRepository(services);

        Assert.Null(await repository.GetActiveAsync());

        await using (var context = new ContextDb(options))
        {
            context.Profiles.Add(new ProfileDb("Sam") { IsActive = true });
            await context.SaveChangesAsync();
        }

        var active = await repository.GetActiveAsync();

        Assert.NotNull(active);
        Assert.Equal("Sam", active.Name);
        Assert.True(active.IsActive);
    }

    [Fact]
    public async Task ChangingActiveProfileIsAtomicAndRejectsMissingProfile()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ContextDb>()
            .UseSqlite(connection)
            .Options;
        uint firstId;
        uint secondId;

        await using (var context = new ContextDb(options))
        {
            await context.Database.MigrateAsync();
            var first = new ProfileDb("Alex");
            var second = new ProfileDb("Sam");
            context.Profiles.AddRange(first, second);
            await context.SaveChangesAsync();
            firstId = first.Id;
            secondId = second.Id;
        }

        var factory = Substitute.For<IDbContextFactory<ContextDb>>();
        factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromResult(new ContextDb(options)));
        using var services = new ServiceCollection()
            .AddSingleton(factory)
            .BuildServiceProvider();
        var repository = new ProfileRepository(services);

        await repository.SetActiveAsync(firstId);
        await repository.SetActiveAsync(secondId);
        await repository.SetActiveAsync(secondId);
        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.SetActiveAsync(uint.MaxValue));

        await using var verification = new ContextDb(options);
        var profiles = await verification.Profiles
                                         .OrderBy(profile => profile.Id)
                                         .ToListAsync();

        Assert.False(profiles[0].IsActive);
        Assert.True(profiles[1].IsActive);
    }
}
