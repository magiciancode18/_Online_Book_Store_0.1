using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Models;

namespace Backend.Repository
{
    public interface IUserRepository
    {
        int AddUser(User user);
        User GetbyEmail(string email);
    }
}