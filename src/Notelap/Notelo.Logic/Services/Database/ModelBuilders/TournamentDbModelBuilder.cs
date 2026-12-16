namespace Notelo.Logic.Services.Database.ModelBuilders;

using Notelo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TournamentDbModelBuilder : IEntityTypeConfiguration<TournamentDb>
{
	public void Configure(EntityTypeBuilder<TournamentDb> builder)
	{
		builder.HasKey(tournament => tournament.Id);
		builder.Property(tournament => tournament.Name).IsRequired().UseCollation("TOURNAMENT_NAME");
		builder.HasIndex(tournament => tournament.Name).IsUnique();
		builder.HasOne<FederationDb>().WithMany().HasForeignKey(tournament => tournament.NationalFederationId).OnDelete(DeleteBehavior.Restrict);
		builder.ToTable(table => table.HasCheckConstraint("CK_Tournaments_NationalFederation",
			"\"NationalFederationId\" IS NOT 1 AND (\"NationalFederationId\" IS NOT NULL OR \"NationalKFactor\" IS NULL)"));
	}
}
