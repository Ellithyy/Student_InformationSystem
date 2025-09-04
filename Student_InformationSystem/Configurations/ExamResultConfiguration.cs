using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIS.Models;

namespace SIS.Configurations
{
    public class ExamResultConfiguration : IEntityTypeConfiguration<ExamResult>
    {
        public void Configure(EntityTypeBuilder<ExamResult> builder)
        {
            builder.HasKey(er => er.ExamResultId);

            builder.Property(er => er.Score).IsRequired();

            builder.HasOne(er => er.Exam)
                   .WithMany(e => e.ExamResults)
                   .HasForeignKey(er => er.ExamId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(er => er.Student)
                   .WithMany(s => s.ExamResults)
                   .HasForeignKey(er => er.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
