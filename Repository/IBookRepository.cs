using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Models;

namespace Backend.Repository
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetBooks();
        int AddBook(Book book);
        int EditBook(Book book);
        Book SearchBook(string title);
        int DeleteBook(int id);
    }
}