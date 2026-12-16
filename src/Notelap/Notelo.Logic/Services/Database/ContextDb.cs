namespace Notelo.Logic.Services.Database;

using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Notelo.Logic.Services.Database.ModelBuilders;
using Notelo.Logic.Services.Database.Models;

public class ContextDb : DbContext
{
	public ContextDb(DbContextOptions<ContextDb> options) : base(options)
	{
		if (Database.GetDbConnection() is SqliteConnection connection)
			connection.CreateCollation("TOURNAMENT_NAME", StringComparer.OrdinalIgnoreCase.Compare);
	}

	public DbSet<SettingsDb> Settings => Set<SettingsDb>();

	public DbSet<PlayerDb> Players => Set<PlayerDb>();
	public DbSet<FederationDb> Federations => Set<FederationDb>();
	public DbSet<PlayerIdentifierDb> PlayerIdentifiers => Set<PlayerIdentifierDb>();
	public DbSet<TournamentDb> Tournaments => Set<TournamentDb>();
	public DbSet<ParticipationDb> Participations => Set<ParticipationDb>();
	public DbSet<RoundDb> Rounds => Set<RoundDb>();
	public DbSet<GameDb> Games => Set<GameDb>();
	public DbSet<RoundResultDb> RoundResults => Set<RoundResultDb>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		modelBuilder.ApplyConfiguration(new SettingsDbModelBuilder());
		modelBuilder.ApplyConfiguration(new PlayerDbModelBuilder());
		modelBuilder.ApplyConfiguration(new FederationDbModelBuilder());
		modelBuilder.ApplyConfiguration(new PlayerIdentifierDbModelBuilder());
		modelBuilder.ApplyConfiguration(new TournamentDbModelBuilder());
		modelBuilder.ApplyConfiguration(new ParticipationDbModelBuilder());
		modelBuilder.ApplyConfiguration(new RoundDbModelBuilder());
		modelBuilder.ApplyConfiguration(new GameDbModelBuilder());
		modelBuilder.ApplyConfiguration(new RoundResultDbModelBuilder());
	}
}
