namespace Notelo.Logic.Services.Database.ModelBuilders;

using Notelo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class GameDbModelBuilder : IEntityTypeConfiguration<GameDb>
{
	public void Configure(EntityTypeBuilder<GameDb> builder)
	{
		builder.HasKey(game => game.Id);
		builder.HasAlternateKey(game => new { game.Id, game.RoundId });
		builder.HasOne<RoundDb>().WithMany().HasForeignKey(game => game.RoundId).OnDelete(DeleteBehavior.Cascade);
	}
}
