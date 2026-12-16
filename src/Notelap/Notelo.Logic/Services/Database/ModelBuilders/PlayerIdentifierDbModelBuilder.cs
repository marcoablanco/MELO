namespace Notelo.Logic.Services.Database.ModelBuilders;

using Notelo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PlayerIdentifierDbModelBuilder : IEntityTypeConfiguration<PlayerIdentifierDb>
{
	public void Configure(EntityTypeBuilder<PlayerIdentifierDb> builder)
	{
		builder.HasKey(identifier => identifier.Id);
		builder.Property(identifier => identifier.Identifier).IsRequired();
		builder.HasIndex(identifier => new { identifier.PlayerId, identifier.FederationId }).IsUnique();
		builder.HasIndex(identifier => new { identifier.FederationId, identifier.Identifier });
		builder.HasOne<PlayerDb>().WithMany().HasForeignKey(identifier => identifier.PlayerId).OnDelete(DeleteBehavior.Cascade);
		builder.HasOne<FederationDb>().WithMany().HasForeignKey(identifier => identifier.FederationId).OnDelete(DeleteBehavior.Restrict);
	}
}
