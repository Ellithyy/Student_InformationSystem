using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIS.Models;

namespace SIS.Configurations
{
    public class LibraryConfiguration : IEntityTypeConfiguration<Library>
    {
        public void Configure(EntityTypeBuilder<Library> builder)
        {
            builder.HasKey(l => l.LibraryId);

            builder.Property(l => l.Name).IsRequired().HasMaxLength(200);
            builder.Property(l => l.Location).IsRequired().HasMaxLength(200);
        }
    }
}
