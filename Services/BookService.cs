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
    public class BookService : IBookService
    {
        private readonly IBookRepository rp;
        private readonly IMapper mapper;
        public BookService(IBookRepository _rp , IMapper _mapper)
        {
            this.rp = _rp;
            this.mapper = _mapper;
        }
        string IBookService.AddallBook(BookDto dto)
        {
           var ExistingBook = rp.SearchBook(dto.Title);
           if(ExistingBook != null)
            {
                return "Book is already Existing";
            }
             var Book = mapper.Map<Book>(dto);
             rp.AddBook(Book);

             return "Book Add Successfully";
        }

        int IBookService.DeleteBook(int id)
        {
            return rp.DeleteBook(id);
        }

        IEnumerable<BookDto> IBookService.GetallBook()
        {
            var Books = rp.GetBooks();
            return mapper.Map<IEnumerable<BookDto>>(Books);
        }

        BookDto IBookService.SearchBook(string title)
        {
            var Book = rp.GetBooks().FirstOrDefault(t=>t.Title == title);
            return mapper.Map<BookDto>(Book);
        }

        int IBookService.UpdateBook(BookDto dto)
        {
            var book= mapper.Map<Book>(dto);

            if(book == null)
            {
                return 0;
            }
            return rp.EditBook(book);
        }
    }
}