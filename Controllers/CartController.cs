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
    public class CartController : ControllerBase
    {
        private readonly ICartService CS;
        public CartController(ICartService _CS)
        {
            this.CS = _CS; 
        }

        [HttpGet("Getcart")]
        public IActionResult Getcarts()
        {
            var cart = CS.GetCartItems();
            return Ok(cart);
        }
        
        [HttpPost("Addcarts")]
        public IActionResult AddCart(CartDto dto)
        {
            var cart = CS.AddintoCart(dto);
            return Ok(cart);
        }
        
        [HttpPut("update")]
        public IActionResult UpdateCart(CartDto dto)
        {
            var uc = CS.UpdateCart(dto);
            return Ok(uc);
        }
         
        [HttpDelete("delete")]
        public IActionResult DeleteCart(int id)
        {
            var dc = CS.Deletecart(id);
            return Ok(dc);
        }
    }
}