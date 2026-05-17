using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Models;

namespace Backend.Repository
{
    public interface IAuthorRepository
    {
        IEnumerable<Author> GetAuthors();
        int AddAuthor(Author author);
        int EditAuthor(Author author);
        Author SearchbyName(string name);
        int DeleteAuthor(int id);
    }
}