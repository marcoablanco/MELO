namespace Notelo.Logic.Services.Database.ModelBuilders;

using Notelo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class RoundDbModelBuilder : IEntityTypeConfiguration<RoundDb>
{
	public void Configure(EntityTypeBuilder<RoundDb> builder)
	{
		builder.HasKey(round => round.Id);
		builder.HasAlternateKey(round => new { round.Id, round.TournamentId });
		builder.HasIndex(round => new { round.TournamentId, round.Number }).IsUnique();
		builder.HasOne<TournamentDb>().WithMany().HasForeignKey(round => round.TournamentId).OnDelete(DeleteBehavior.Cascade);
	}
}
