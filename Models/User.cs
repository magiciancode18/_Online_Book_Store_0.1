using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }

        // One User → One Cart
        public Cart Cart { get; set; }

        // One User → Many Orders
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}