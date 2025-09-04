using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class Classroom
    {
        [Key]
        public int ClassroomId { get; set; }

        [Required, MaxLength(100)]
        public string Building { get; set; }

        [Required, MaxLength(50)]
        public string RoomNumber { get; set; }

        [Required]
        public int Capacity { get; set; }

        public ICollection<CourseSchedule> CourseSchedules { get; set; }
    }
}
