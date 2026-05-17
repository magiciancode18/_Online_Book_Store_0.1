using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Models;

namespace Backend.Repository
{
    public interface ICartRepository
    {
        IEnumerable<Cart> GetCarts();
        int AddCart(Cart cart);
        int EditCart(Cart cart);
        Cart CartSearch(int id);
        int Deletecart(int id);
    }
}