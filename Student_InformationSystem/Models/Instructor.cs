using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class Instructor
    {
        [Key]
        public int InstructorId { get; set; }

        [Required, MaxLength(200)]
        public string FullName { get; set; }

        [Required, MaxLength(150)]
        public string Email { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [Required]
        public DateTime HireDate { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public ICollection<CourseSchedule> CourseSchedules { get; set; }
    }
}
