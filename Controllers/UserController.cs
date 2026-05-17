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
    public class UserController : ControllerBase
    {
        private readonly IUserService service;
        public UserController(IUserService _service)
        {
            this.service = _service;
        }

        [HttpPost("Register")] 
        public IActionResult Register(RegisterDto dto)
        {
            var user = service.Register(dto);

            if (user == "User already Existing")
            {
                return BadRequest(user);
            }

            return Ok(user);
        }

        [HttpPost("Login")] 
        public IActionResult Login(LoginDto dto)
        {
            var user = service.Login(dto);
            

           if (user == "user not found" || user == "invalid Password")
            {
                return Unauthorized(user);
            }

            return Ok(user);
        }

    }
}