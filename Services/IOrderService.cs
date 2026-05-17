using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Dto;

namespace Backend.Services
{
    public interface IOrderService
    {
       IEnumerable<OrderDto> GetOrders();  
       string Addorders(OrderDto dto);
       OrderDto SearchOrder(int userid);
    }
}