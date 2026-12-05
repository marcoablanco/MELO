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

	public DbSet<PlayerTournamentDb> PlayerTournaments => Set<PlayerTournamentDb>();

	public DbSet<TournamentGameDb> TournamentGames => Set<TournamentGameDb>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		modelBuilder.ApplyConfiguration(new ProfileDbModelBuilder());
		modelBuilder.ApplyConfiguration(new SettingsDbModelBuilder());
		modelBuilder.ApplyConfiguration(new PlayerTournamentDbModelBuilder());
		modelBuilder.ApplyConfiguration(new TournamentGameDbModelBuilder());
	}
}
