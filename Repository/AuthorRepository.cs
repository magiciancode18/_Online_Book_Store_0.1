using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Data;
using Backend.Models;

namespace Backend.Repository
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly AppDbContext appDb;
        public AuthorRepository(AppDbContext _appDb)
        {
            this.appDb = _appDb;
        }
        int IAuthorRepository.AddAuthor(Author author)
        {
            appDb.Authors.Add(author);
            var items = appDb.SaveChanges();
            return items;
        }

        int IAuthorRepository.DeleteAuthor(int id)
        {
            var items = appDb.Authors.FirstOrDefault(t=>t.AuthorId == id);
            appDb.Authors.Remove(items);
            return appDb.SaveChanges();
        }

        int IAuthorRepository.EditAuthor(Author author)
        {
            var A = appDb.Authors.FirstOrDefault(t => t.AuthorId == author.AuthorId);

            if (A == null)
            {
                return 0; 
            }
            A.Name = author.Name;
            A.Bio = author.Bio;

            return appDb.SaveChanges();
        }

        IEnumerable<Author> IAuthorRepository.GetAuthors()
        {
            return appDb.Authors.ToList();
        }

        Author IAuthorRepository.SearchbyName(string name)
        {
            var items = appDb.Authors.FirstOrDefault(t => t.Name == name);
            return items;
        }
    }
}