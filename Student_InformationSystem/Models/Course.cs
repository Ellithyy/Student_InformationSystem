using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public int Credits { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<Assignment> Assignments { get; set; }
        public ICollection<Exam> Exams { get; set; }
        public ICollection<CourseSchedule> CourseSchedules { get; set; }
    }
}
