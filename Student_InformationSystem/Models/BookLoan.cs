using System;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class BookLoan
    {
        [Key]
        public int LoanId { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        public DateTime LoanDate { get; set; }

        public DateTime? ReturnDate { get; set; }
    }
}
