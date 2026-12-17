namespace Notelo.Logic.Services.Database.ModelBuilders;

using Notelo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ParticipationDbModelBuilder : IEntityTypeConfiguration<ParticipationDb>
{
	public void Configure(EntityTypeBuilder<ParticipationDb> builder)
	{
		builder.HasKey(participation => participation.Id);
		builder.HasAlternateKey(participation => new { participation.Id, participation.TournamentId });
		builder.HasIndex(participation => new { participation.TournamentId, participation.PlayerId }).IsUnique();
		builder.Property(participation => participation.AnonymousName);
		builder.HasOne<TournamentDb>().WithMany().HasForeignKey(participation => participation.TournamentId).OnDelete(DeleteBehavior.Cascade);
		builder.HasOne<PlayerDb>().WithMany().HasForeignKey(participation => participation.PlayerId).OnDelete(DeleteBehavior.SetNull);
	}
}
