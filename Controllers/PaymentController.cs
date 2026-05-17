using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Dto;
using Backend.Repository;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService ps;
        public PaymentController(IPaymentService _ps)
        {
            this.ps =_ps;
        }

        [HttpPost("pay")]
        public IActionResult Addtopayment(PaymentDto dto)
        {
            var payment= ps.gatwaytopayment(dto);
            return Ok(payment);
        }

        [HttpGet("{Orderid}")]  
        public IActionResult Getpaymentbyid(int Orderid)
        {
            var payment = ps.searchbyid(Orderid);
            return Ok(payment);
        }
    }
}