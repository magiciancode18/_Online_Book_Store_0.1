using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Dto
{
    public class OrderItemDto
    {
        public int OrderId { get; set; }
        public int BookId { get; set; }

        public int Quantity { get; set; }
        public double Price { get; set; }
    }
}