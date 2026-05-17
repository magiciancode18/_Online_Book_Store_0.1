using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Backend.Dto;
using Backend.Models;
using Backend.Repository;

namespace Backend.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository or;
        private readonly IMapper mapper;
        public OrderService(IOrderRepository _or ,IMapper _mapper)
        {
            this.or = _or;
            this.mapper =_mapper;
        }

        string IOrderService.Addorders(OrderDto dto)
        {
            var Existingorder = or.SearchOrder(dto.UserId);
            if(Existingorder != null)
            {
               return "order is already existing"; 
            }
            var order = mapper.Map<Order>(dto);
            or.AddOrder(order);

            return "Order is added successfully";
        }

        IEnumerable<OrderDto> IOrderService.GetOrders()
        {
            var order =or.GetOrders();
            return mapper.Map<IEnumerable<OrderDto>>(order);
        }

        OrderDto IOrderService.SearchOrder(int userid)
        {
            var items = or.GetOrders().FirstOrDefault(t=>t.UserId == userid);
            return mapper.Map<OrderDto>(items);
        }
    }
}