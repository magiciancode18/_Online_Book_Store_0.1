using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Data;
using Backend.Models;

namespace Backend.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext context;
        public UserRepository(AppDbContext _context)
        {
            this.context = _context;
        }
        int IUserRepository.AddUser(User user)
        {
            context.Users.Add(user);
            var item = context.SaveChanges();
            return item;
        }

        User IUserRepository.GetbyEmail(string email)
        {
            var item = context.Users.FirstOrDefault(t=>t.Email==email);
            return item;
        }
    }
}