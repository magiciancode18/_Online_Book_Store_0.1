using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Backend.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime OrderDate { get; set; }

        public double TotalAmount { get; set; }

        public string? Status { get; set; }

        // One Order → Many OrderItems
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // One Order → One Payment
        public Payment Payment { get; set; }
    }
}