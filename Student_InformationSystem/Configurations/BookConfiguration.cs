using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIS.Models;

namespace SIS.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.BookId);

            builder.Property(b => b.Title).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Author).IsRequired().HasMaxLength(200);
            builder.Property(b => b.ISBN).IsRequired().HasMaxLength(20);

            builder.HasIndex(b => b.ISBN).IsUnique();

            builder.HasOne(b => b.Library)
                   .WithMany(l => l.Books)
                   .HasForeignKey(b => b.LibraryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
