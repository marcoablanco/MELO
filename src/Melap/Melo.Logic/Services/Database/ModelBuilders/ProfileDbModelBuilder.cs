namespace Melo.Logic.Services.Database.ModelBuilders;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Melo.Logic.Services.Database.Models;

public class ProfileDbModelBuilder : IEntityTypeConfiguration<ProfileDb>
{
	public void Configure(EntityTypeBuilder<ProfileDb> builder)
	{
		builder.HasKey(profile => profile.Id);

		builder.Property(profile => profile.Id)
			   .ValueGeneratedOnAdd();

		builder.Property(profile => profile.Name)
			   .IsRequired();

		builder.HasIndex(profile => profile.IsActive)
			   .IsUnique()
			   .HasFilter("\"IsActive\" = 1");
	}
}
