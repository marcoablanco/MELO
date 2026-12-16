namespace Notelo.Logic.Services.Database.ModelBuilders;

using Notelo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class RoundResultDbModelBuilder : IEntityTypeConfiguration<RoundResultDb>
{
	public void Configure(EntityTypeBuilder<RoundResultDb> builder)
	{
		builder.HasKey(result => result.Id);
		builder.ToTable(table => table.HasCheckConstraint("CK_RoundResults_GameSide",
			"(\"GameId\" IS NULL AND \"GameSide\" IS NULL) OR (\"GameId\" IS NOT NULL AND \"GameSide\" IS NOT NULL AND \"GameSide\" IN (1, 2))"));
		builder.HasIndex(result => new { result.RoundId, result.ParticipationId }).IsUnique();
		builder.HasIndex(result => new { result.GameId, result.GameSide }).IsUnique();
		builder.HasOne<RoundDb>().WithMany()
			   .HasForeignKey(result => new { result.RoundId, result.TournamentId })
			   .HasPrincipalKey(round => new { round.Id, round.TournamentId })
			   .OnDelete(DeleteBehavior.Cascade);
		builder.HasOne<ParticipationDb>().WithMany()
			   .HasForeignKey(result => new { result.ParticipationId, result.TournamentId })
			   .HasPrincipalKey(participation => new { participation.Id, participation.TournamentId })
			   .OnDelete(DeleteBehavior.Cascade);
		builder.HasOne<GameDb>().WithMany()
			   .HasForeignKey(result => new { result.GameId, result.RoundId })
			   .HasPrincipalKey(game => new { game.Id, game.RoundId })
			   .OnDelete(DeleteBehavior.Cascade);
	}
}
