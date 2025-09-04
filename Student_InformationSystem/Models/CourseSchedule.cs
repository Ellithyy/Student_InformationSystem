using System;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class CourseSchedule
    {
        [Key]
        public int ScheduleId { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        public int ClassroomId { get; set; }
        public Classroom Classroom { get; set; }

        [Required, MaxLength(20)]
        public string DayOfWeek { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }
    }
}
