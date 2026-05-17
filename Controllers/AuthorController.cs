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
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService ser;
        public AuthorController(IAuthorService _ser)
        {
            this.ser = _ser;
        }
        [HttpGet("GetAuthors")]
        public IActionResult GetAllAuthor()
        {
            var items = ser.GetAllAuthors();
            return Ok(items);
        }
        
        [HttpPost("Add")]
        public IActionResult AddallAuthor(AuthorDto dto)
        {
            var items = ser.AddAll(dto);
            return Ok(items);
        }
        
        [HttpPost("Search")]
        public IActionResult Search(string name)
        {
           var items = ser.Search(name);
           return Ok(items);
        }

        [HttpPut("Update")] 
        public IActionResult UpdateAuthor(AuthorDto dto)
        {
           var items = ser.Update(dto);
           return Ok(items);
        }
        
        [HttpDelete("DeleteAuthor")]
        public IActionResult DeleteAuthor(int id)
        {
            var item = ser.Delete(id);
            return Ok(item);
        }
    }
}