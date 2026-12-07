namespace Melo.Logic.Services.Database.ModelBuilders;

using Melo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PlayerTournamentDbModelBuilder : IEntityTypeConfiguration<PlayerTournamentDb>
{
	public void Configure(EntityTypeBuilder<PlayerTournamentDb> builder)
	{
		builder.HasKey(playerTournament => playerTournament.Id);

		builder.Property(playerTournament => playerTournament.Id)
			   .ValueGeneratedOnAdd();

		builder.Property(playerTournament => playerTournament.PlayerName)
			   .IsRequired();

		builder.Property(playerTournament => playerTournament.ChrUrl)
			   .IsRequired();

		builder.Property(playerTournament => playerTournament.UpdatedAt)
			   .HasConversion(
				   value => value.UtcTicks,
				   value => new DateTimeOffset(value, TimeSpan.Zero));

		builder.HasOne<ProfileDb>()
			   .WithMany()
			   .HasForeignKey(playerTournament => playerTournament.ProfileId);

		builder.HasOne(playerTournament => playerTournament.Tournament)
			   .WithMany()
			   .HasForeignKey(playerTournament => playerTournament.TournamentId);

		builder.HasMany(playerTournament => playerTournament.Games)
			   .WithOne()
			   .HasForeignKey(game => game.PlayerTournamentId)
			   .OnDelete(DeleteBehavior.Cascade);

		builder.HasIndex(playerTournament => new { playerTournament.ProfileId, playerTournament.UpdatedAt });
		builder.HasIndex(playerTournament => new { playerTournament.TournamentId, playerTournament.ChrPlayerNumber })
			   .IsUnique();
		builder.HasIndex(playerTournament => new { playerTournament.ProfileId, playerTournament.TournamentId })
			   .IsUnique();
	}
}
