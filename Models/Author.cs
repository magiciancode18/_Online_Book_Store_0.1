using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string? Name { get; set; }
        public string? Bio { get; set; }

        // One Author → Many Books
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}