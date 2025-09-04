using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        [Required, MaxLength(200)]
        public string Author { get; set; }

        [Required, MaxLength(20)]
        public string ISBN { get; set; }

        public int LibraryId { get; set; }
        public Library Library { get; set; }

        public ICollection<BookLoan> BookLoans { get; set; }

    }
}
