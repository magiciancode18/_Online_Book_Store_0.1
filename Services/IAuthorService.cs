using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Dto;
using Backend.Models;

namespace Backend.Services
{
    public interface IAuthorService
    {
        IEnumerable<AuthorDto> GetAllAuthors();
        string AddAll(AuthorDto dto);
        int Update(AuthorDto dto);
        AuthorDto Search(string name);
        int Delete(int id);
    }
}