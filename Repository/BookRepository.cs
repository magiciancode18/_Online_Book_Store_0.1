using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Data;
using Backend.Models;

namespace Backend.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext app;
        public BookRepository(AppDbContext _app)
        {
            this.app = _app;
        }
        int IBookRepository.AddBook(Book book)
        {
            app.Books.Add(book);
            var items = app.SaveChanges();
            return items;
        }

        int IBookRepository.DeleteBook(int id)
        {
            var item = app.Books.FirstOrDefault(t=>t.BookId == id);
            app.Books.Remove(item);
            return app.SaveChanges();
        }

        int IBookRepository.EditBook(Book book)
        {
            var B = app.Books.FirstOrDefault(t=>t.BookId == book.BookId);

            if(B == null)
            {
                return 0;
            }

            B.Title = book.Title;
            B.Description = book.Description;
            B.Price = book.Price;
            B.Stock = book.Stock;
            B.AuthorId = book.AuthorId;

            return app.SaveChanges();
        }

        IEnumerable<Book> IBookRepository.GetBooks()
        {
            return app.Books.ToList();
        }

        Book IBookRepository.SearchBook(string title)
        {
           var book= app.Books.FirstOrDefault(t=>t.Title == title);
           return book;
        }
    }
}