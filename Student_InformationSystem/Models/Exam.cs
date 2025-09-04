using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class Exam
    {
        [Key]
        public int ExamId { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        [Required]
        public DateTime ExamDate { get; set; }

        [Required, MaxLength(50)]
        public string Type { get; set; }

        public ICollection<ExamResult> ExamResults { get; set; }
    }
}
