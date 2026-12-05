namespace Melo.Logic.Services.Database.ModelBuilders;

using Melo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TournamentDbModelBuilder : IEntityTypeConfiguration<TournamentDb>
{
	public void Configure(EntityTypeBuilder<TournamentDb> builder)
	{
		builder.HasKey(tournament => tournament.Id);

		builder.Property(tournament => tournament.Id)
			   .ValueGeneratedOnAdd();

		builder.Property(tournament => tournament.Name)
			   .IsRequired();

		builder.Property(tournament => tournament.Url)
			   .IsRequired();
	}
}
