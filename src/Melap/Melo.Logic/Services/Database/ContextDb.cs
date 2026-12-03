namespace Melo.Logic.Services.Database;

using Microsoft.EntityFrameworkCore;
using ModelBuilders;
using Models;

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
