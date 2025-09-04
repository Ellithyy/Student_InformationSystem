using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIS.Models;

namespace SIS.Configurations
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.InstructorId);

            builder.Property(i => i.FullName).IsRequired().HasMaxLength(200);
            builder.Property(i => i.Email).IsRequired().HasMaxLength(150);
            builder.Property(i => i.Phone).HasMaxLength(20);
            builder.Property(i => i.HireDate).IsRequired();

            builder.HasIndex(i => i.Email).IsUnique();

            builder.HasOne(i => i.Department)
                   .WithMany(d => d.Instructors)
                   .HasForeignKey(i => i.DepartmentId)
                   .OnDelete(DeleteBehavior.NoAction); // مهم
        }
    }
}
