using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class ExamResult
    {
        [Key]
        public int ExamResultId { get; set; }

        public int ExamId { get; set; }
        public Exam Exam { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        public decimal Score { get; set; }
    }
}
