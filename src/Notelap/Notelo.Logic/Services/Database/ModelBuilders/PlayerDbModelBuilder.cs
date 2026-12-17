namespace Notelo.Logic.Services.Database.ModelBuilders;

using Notelo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PlayerDbModelBuilder : IEntityTypeConfiguration<PlayerDb>
{
	public void Configure(EntityTypeBuilder<PlayerDb> builder)
	{
		builder.HasKey(player => player.Id);
		builder.Property(player => player.Name).IsRequired();
		builder.Property(player => player.FideKFactor).HasDefaultValue(20);
		builder.Property(player => player.IsFavorite).HasDefaultValue(false);
	}
}
