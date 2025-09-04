using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class Assignment
    {
        [Key]
        public int AssignmentId { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public ICollection<Submission> Submissions { get; set; }
    }
}
