using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataModel.Entities.Configurations
{
    public class LanguageConfiguration : IEntityTypeConfiguration<Language>
    {
        public void Configure(EntityTypeBuilder<Language> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.LanguageCode).IsRequired().HasMaxLength(35);

            builder.HasIndex(e => e.LanguageCode).IsUnique();
        }
    }
}
