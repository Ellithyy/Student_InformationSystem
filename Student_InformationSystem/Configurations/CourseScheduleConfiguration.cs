using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIS.Models;

namespace SIS.Configurations
{
    public class CourseScheduleConfiguration : IEntityTypeConfiguration<CourseSchedule>
    {
        public void Configure(EntityTypeBuilder<CourseSchedule> builder)
        {
            builder.HasKey(cs => cs.ScheduleId);

            builder.Property(cs => cs.DayOfWeek).IsRequired().HasMaxLength(20);
            builder.Property(cs => cs.StartTime).IsRequired();
            builder.Property(cs => cs.EndTime).IsRequired();

            builder.HasOne(cs => cs.Course)
                   .WithMany(c => c.CourseSchedules)
                   .HasForeignKey(cs => cs.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cs => cs.Instructor)
                   .WithMany(i => i.CourseSchedules)
                   .HasForeignKey(cs => cs.InstructorId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cs => cs.Classroom)
                   .WithMany(c => c.CourseSchedules)
                   .HasForeignKey(cs => cs.ClassroomId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
