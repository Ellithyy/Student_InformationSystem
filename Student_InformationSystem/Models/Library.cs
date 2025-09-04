using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIS.Models
{
    public class Library
    {
        [Key]
        public int LibraryId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; }

        [Required, MaxLength(200)]
        public string Location { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
