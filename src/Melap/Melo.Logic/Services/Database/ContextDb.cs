namespace Melo.Logic.Services.Database;

using Microsoft.EntityFrameworkCore;
using Melo.Logic.Services.Database.ModelBuilders;
using Melo.Logic.Services.Database.Models;

public class ContextDb : DbContext
{
	public ContextDb(DbContextOptions<ContextDb> options) : base(options)
	{
	}

	public DbSet<ProfileDb> Profiles => Set<ProfileDb>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		modelBuilder.ApplyConfiguration(new ProfileDbModelBuilder());
	}
}
