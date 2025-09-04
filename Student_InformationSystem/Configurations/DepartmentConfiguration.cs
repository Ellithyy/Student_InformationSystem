using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIS.Models;

namespace SIS.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d => d.DepartmentId);

            builder.Property(d => d.Name).IsRequired().HasMaxLength(200);
            builder.Property(d => d.OfficeLocation).HasMaxLength(100);

            builder.HasIndex(d => d.Name).IsUnique();

            builder.HasOne(d => d.HeadOfDepartment)
                   .WithMany()
                   .HasForeignKey(d => d.HeadOfDepartmentId)
                   .OnDelete(DeleteBehavior.NoAction); // 💡 برضه كسر الكاسكيد
        }
    }
}
