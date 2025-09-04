using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIS.Models;

namespace SIS.Configurations
{
    public class ClassroomConfiguration : IEntityTypeConfiguration<Classroom>
    {
        public void Configure(EntityTypeBuilder<Classroom> builder)
        {
            builder.HasKey(c => c.ClassroomId);

            builder.Property(c => c.Building).IsRequired().HasMaxLength(100);
            builder.Property(c => c.RoomNumber).IsRequired().HasMaxLength(50);
            builder.Property(c => c.Capacity).IsRequired();
        }
    }
}
