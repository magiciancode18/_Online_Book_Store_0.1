using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Dto;

namespace Backend.Services
{
    public interface IUserService
    {
        string Login(LoginDto dto);
        string Register(RegisterDto dto);
    }
}