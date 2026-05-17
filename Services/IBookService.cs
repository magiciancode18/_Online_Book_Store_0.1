using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Dto;

namespace Backend.Services
{
    public interface IBookService
    {
        IEnumerable<BookDto> GetallBook();
        string AddallBook(BookDto dto);
        int UpdateBook(BookDto dto);
        BookDto SearchBook(string title);
        int DeleteBook(int id);
    }
}