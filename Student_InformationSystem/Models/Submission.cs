using System;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class Submission
    {
        [Key]
        public int SubmissionId { get; set; }

        public int AssignmentId { get; set; }
        public Assignment Assignment { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        public DateTime SubmissionDate { get; set; }

        public decimal? Grade { get; set; }
    }
}
