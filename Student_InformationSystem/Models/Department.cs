using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(100)]
        public string OfficeLocation { get; set; }

        public int? HeadOfDepartmentId { get; set; }
        public Instructor HeadOfDepartment { get; set; }

        public ICollection<Student> Students { get; set; }
        public ICollection<Instructor> Instructors { get; set; }
        public ICollection<Course> Courses { get; set; }
    }
}
