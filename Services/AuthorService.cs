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
    public class AuthorService : IAuthorService
    {
        private readonly IMapper mapper;
        private readonly IAuthorRepository repo;
        public AuthorService(IAuthorRepository _repo, IMapper _mapper)
        {
            this.repo = _repo;
            this.mapper = _mapper;
        }
        string IAuthorService.AddAll(AuthorDto dto)
        {
            var Existingauthor = repo.SearchbyName(dto.Name);

            if (Existingauthor != null)
            {
                return "Author Already Exist Here";
            }

            var author = mapper.Map<Author>(dto);
            repo.AddAuthor(author);

            return "Author add Successfully";
        }

        int IAuthorService.Delete(int id)
        {
            return repo.DeleteAuthor(id);
        }

        IEnumerable<AuthorDto> IAuthorService.GetAllAuthors()
        {
            var author = repo.GetAuthors();
            return mapper.Map<IEnumerable<AuthorDto>>(author);
        }

        AuthorDto IAuthorService.Search(string name)
        {
            var author = repo.GetAuthors().FirstOrDefault(t => t.Name == name);
            return mapper.Map<AuthorDto>(author);
        }

        int IAuthorService.Update(AuthorDto dto)
        {
            var author = mapper.Map<Author>(dto);

            if (author == null)
            {
                return 0; 
            }
            return repo.EditAuthor(author);
        }
    }
}