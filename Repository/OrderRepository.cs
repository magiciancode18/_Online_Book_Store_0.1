using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Data;
using Backend.Models;

namespace Backend.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext Adb;
        public OrderRepository(AppDbContext _Adb)
        {
            this.Adb = _Adb;
        }
        int IOrderRepository.AddOrder(Order order)
        {
            Adb.Orders.Add(order);
            var item = Adb.SaveChanges();
            return item;
        }

        IEnumerable<Order> IOrderRepository.GetOrders()
        {
            return Adb.Orders.ToList<Order>();
        }

        Order IOrderRepository.SearchOrder(int userid)
        {
           var order = Adb.Orders.FirstOrDefault(t=>t.UserId == userid);
           return order;
        }
    }
}