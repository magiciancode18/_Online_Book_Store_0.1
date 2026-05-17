using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Dto
{
    public class BookDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
        public int AuthorId { get; set; }
        public string? Name { get; set; }

    }
}