namespace Notelo.Logic.Services.Database.ModelBuilders;

using Notelo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class FederationDbModelBuilder : IEntityTypeConfiguration<FederationDb>
{
	public void Configure(EntityTypeBuilder<FederationDb> builder)
	{
		builder.HasKey(federation => federation.Id);
		builder.Property(federation => federation.Name).IsRequired().UseCollation("NOCASE");
		builder.HasIndex(federation => federation.Name).IsUnique();
		builder.HasData(new FederationDb { Id = FederationDb.FideId, Name = "FIDE" },
						new FederationDb { Id = FederationDb.FadaId, Name = "FADA" },
						new FederationDb { Id = FederationDb.FegaxaId, Name = "FEGAXA" });
	}
}
