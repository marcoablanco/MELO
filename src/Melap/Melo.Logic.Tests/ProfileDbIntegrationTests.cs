namespace Melo.Logic.Tests;

using Melo.Logic.Services.Database;
using Melo.Logic.Services.Database.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

public sealed class ProfileDbIntegrationTests : BaseService
{
	[Fact]
	public async Task ProfilesArePersistedWithGeneratedIds()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;

		await using (var context = new ContextDb(options))
		{
			await context.Database.MigrateAsync();
			context.Profiles.Add(new ProfileDb("Alex"));
			context.Profiles.Add(new ProfileDb("Sam"));
			await context.SaveChangesAsync();
		}

		await using (var context = new ContextDb(options))
		{
			var profiles = await context.Profiles.OrderBy(profile => profile.Id).ToListAsync();
			Assert.Equal(2, profiles.Count);
			Assert.True(profiles[0].Id > 0);
			Assert.True(profiles[1].Id > profiles[0].Id);
			Assert.Equal("Alex", profiles[0].Name);
			Assert.Equal("Sam", profiles[1].Name);
		}
	}
}
