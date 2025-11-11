using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataModel.Entities.Configurations
{
    public class DefinitionConfiguration : IEntityTypeConfiguration<Definition>
    {
        public void Configure(EntityTypeBuilder<Definition> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasOne(e => e.Word).WithMany();
            builder.HasOne(e => e.Language).WithMany();
            builder.Property(e => e.DefinitionText).IsRequired().HasMaxLength(256);
        }
    }
}
