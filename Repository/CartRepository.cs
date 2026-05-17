using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Data;
using Backend.Models;

namespace Backend.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext Ad;
        public CartRepository(AppDbContext _Ad)
        {
            this.Ad = _Ad;
        }
        int ICartRepository.AddCart(Cart cart)
        {
            Ad.Carts.Add(cart);
            var items = Ad.SaveChanges();
            return items;
        }

        Cart ICartRepository.CartSearch(int id)
        {
           var cart = Ad.Carts.FirstOrDefault(t=>t.UserId ==id);
           return cart;
        }

        int ICartRepository.Deletecart(int id)
        {
            var items =Ad.Carts.FirstOrDefault(t=>t.CartId ==id);
            Ad.Carts.Remove(items);
            return Ad.SaveChanges();
        }

        int ICartRepository.EditCart(Cart cart)
        {
            
            var C = Ad.Carts.FirstOrDefault(t=>t.CartId ==cart.CartId);

            if(C == null)
            {
                return 0;
            }

           C.CartId = cart.CartId;
           C.UserId = cart.UserId;
           C.User = cart.User;

           return Ad.SaveChanges();
        }

        IEnumerable<Cart> ICartRepository.GetCarts()
        {
            return Ad.Carts.ToList();
        }
    }
}