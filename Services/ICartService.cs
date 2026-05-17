using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Dto;
using Backend.Models;

namespace Backend.Services
{
    public interface ICartService
    {
        IEnumerable<CartDto> GetCartItems();
        string AddintoCart(CartDto dto);
        int UpdateCart(CartDto dto);
        CartDto SearchCart(int id);
        int Deletecart(int id);
    }
}