using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Dto;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService os;
        public OrderController(IOrderService _os)
        {
            this.os = _os;
        }
        
        [HttpGet("getorders")]
        public IActionResult GetallOrders()
        {
            var order = os.GetOrders();
            return Ok(order);
        }

        [HttpPost("addorders")] 
        public IActionResult AddOrders(OrderDto dto)
        {
            var order= os.Addorders(dto);
            return Ok(order);
        }
        
        [HttpGet("byid")]
        public IActionResult Getorderbyid(int userid)
        {
            var search = os.SearchOrder(userid);
            return Ok(search);
        }
    }
}