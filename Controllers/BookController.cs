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
    public class BookController : ControllerBase
    {
        private readonly IBookService Sb;
        public BookController(IBookService _Sb)
        {
            this.Sb =_Sb;
        }

        [HttpGet("Books")]
        public IActionResult GetBooks()
        {
           var book = Sb.GetallBook();
           return Ok(book);
        }

        [HttpPost("AddBook")]  
        public IActionResult AddallBook(BookDto dto)
        {
            var Books = Sb.AddallBook(dto);
            return Ok (Books);
        }
        
        [HttpPost("Search")]
        public IActionResult SearchBook(string title)
        {
            var book = Sb.SearchBook(title); 
            return Ok(book);
        }
        
        [HttpPut("Update")]
        public IActionResult UpdateBook(BookDto dto)
        {
            var UpdateBook = Sb.UpdateBook(dto);
            return Ok(UpdateBook);
        }

        [HttpDelete("Delete")]  
        public IActionResult DeleteBook(int id)
        {
            var DeleteBook = Sb.DeleteBook(id);
            return Ok(DeleteBook);
        }
    }
}