using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIS.Models;

namespace SIS.Configurations
{
    public class BookLoanConfiguration : IEntityTypeConfiguration<BookLoan>
    {
        public void Configure(EntityTypeBuilder<BookLoan> builder)
        {
            builder.HasKey(bl => bl.LoanId);

            builder.Property(bl => bl.LoanDate).IsRequired();

            builder.HasOne(bl => bl.Book)
                   .WithMany(b => b.BookLoans)
                   .HasForeignKey(bl => bl.BookId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(bl => bl.Student)
                   .WithMany(s => s.BookLoans)
                   .HasForeignKey(bl => bl.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
