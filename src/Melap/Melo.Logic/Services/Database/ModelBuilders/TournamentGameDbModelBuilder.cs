namespace Melo.Logic.Services.Database.ModelBuilders;

using Melo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TournamentGameDbModelBuilder : IEntityTypeConfiguration<TournamentGameDb>
{
	public void Configure(EntityTypeBuilder<TournamentGameDb> builder)
	{
		builder.HasKey(game => game.Id);
		builder.Property(game => game.Id).ValueGeneratedOnAdd();
		builder.HasIndex(game => new { game.PlayerTournamentId, game.Round }).IsUnique();
	}
}
