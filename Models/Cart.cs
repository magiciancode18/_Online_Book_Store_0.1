using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Models
{
    public class Cart
    {
        public int CartId { get; set; }

        public int UserId { get; set; }

        // One Cart → One User
        public User User { get; set; }

        // One Cart → Many CartItems
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}