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

	public DbSet<SettingsDb> Settings => Set<SettingsDb>();

	public DbSet<TournamentDb> Tournaments => Set<TournamentDb>();

	public DbSet<PlayerTournamentDb> PlayerTournaments => Set<PlayerTournamentDb>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		modelBuilder.ApplyConfiguration(new ProfileDbModelBuilder());
		modelBuilder.ApplyConfiguration(new SettingsDbModelBuilder());
		modelBuilder.ApplyConfiguration(new TournamentDbModelBuilder());
		modelBuilder.ApplyConfiguration(new PlayerTournamentDbModelBuilder());
	}
}
