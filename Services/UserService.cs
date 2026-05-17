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
    public class UserService : IUserService
    {
        private readonly IUserRepository repository;
        private readonly IMapper mapper;
        public UserService(IUserRepository _repository ,IMapper _mapper)
        {
            this.repository = _repository;
            this.mapper = _mapper;
        }
        string IUserService.Login(LoginDto dto)
        {
            var user = repository.GetbyEmail(dto.Email);

            if(user == null)
            {
                return "user not found";
            }

            if(user.Password != dto.Password)
            {
                return "invalid Password";
            }

            return "Login Successfully";
        }

        string IUserService.Register(RegisterDto dto)
        {
            var ExistingUser = repository.GetbyEmail(dto.Email);
            if(ExistingUser != null)
            {
                return "User already Existing";
            }

            var user= mapper.Map<User>(dto);
            repository.AddUser(user);

            return "User Registered Successfully";
        }
    }
}