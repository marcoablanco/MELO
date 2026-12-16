namespace Notelo.Logic.Services.Database.ModelBuilders;

using Notelo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SettingsDbModelBuilder : IEntityTypeConfiguration<SettingsDb>
{
	public void Configure(EntityTypeBuilder<SettingsDb> builder)
	{
		builder.HasKey(settings => settings.Id);

		builder.Property(settings => settings.Id)
			   .ValueGeneratedNever();
	}
}
