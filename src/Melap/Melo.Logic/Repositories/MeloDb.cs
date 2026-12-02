namespace Melo.Logic.Repositories;

using Melo.Logic.Repositories.Models;
using Microsoft.EntityFrameworkCore;

public class MeloDb : DbContext
{
	public MeloDb(DbContextOptions<MeloDb> options) : base(options)
	{
	}

	public DbSet<TournamentDb> Tournaments { get; set; }

	public DbSet<PlayerDb> Players { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<TournamentDb>(entity =>
		{
			entity.HasKey(t => t.Id);
			entity.Property(t => t.Id).ValueGeneratedNever();
			entity.Property(t => t.Name).HasMaxLength(256);
		});

		modelBuilder.Entity<PlayerDb>(entity =>
		{
			entity.HasKey(p => new { p.Id, p.TournamentId });
			entity.Property(p => p.Id).ValueGeneratedNever();
			entity.Property(p => p.Name).HasMaxLength(128);
			entity.HasOne<TournamentDb>()
				  .WithMany()
				  .HasForeignKey(p => p.TournamentId);
		});
	}
}