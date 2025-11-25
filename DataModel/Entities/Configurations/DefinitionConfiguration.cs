using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataModel.Entities.Configurations
{
    public class DefinitionConfiguration : IEntityTypeConfiguration<Definition>
    {
        public void Configure(EntityTypeBuilder<Definition> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasOne(e => e.Word).WithMany().OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Language).WithMany().OnDelete(DeleteBehavior.Restrict);
            builder.Property(e => e.DefinitionText).IsRequired().HasMaxLength(256);
        }
    }
}
