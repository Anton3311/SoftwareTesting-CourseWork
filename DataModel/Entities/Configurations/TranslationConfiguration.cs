using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataModel.Entities.Configurations
{
    public class TranslationConfiguration : IEntityTypeConfiguration<Translation>
    {
        public void Configure(EntityTypeBuilder<Translation> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.TranslatedWord).IsRequired().HasMaxLength(128);

            builder.HasOne(e => e.Word).WithMany().IsRequired().OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Language).WithMany().IsRequired().OnDelete(DeleteBehavior.Restrict);
        }
    }
}
