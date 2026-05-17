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
    public class CartService : ICartService
    {
        private readonly ICartRepository Ct;
        private readonly IMapper mapper;
        public CartService(ICartRepository _Ct , IMapper _mapper)
        {
            this.Ct = _Ct;
            this.mapper = _mapper;
        }
        string ICartService.AddintoCart(CartDto dto)
        {
            var C = Ct.CartSearch(dto.UserId);
            if(C != null)
            {
                return "cart is available";
            }

            var cart = mapper.Map<Cart>(dto);
            Ct.AddCart(cart);

            return "Cart add Successfully";
        }

        int ICartService.Deletecart(int id)
        {
            return Ct.Deletecart(id);
        }

        IEnumerable<CartDto> ICartService.GetCartItems()
        {
            var items = Ct.GetCarts();
            return mapper.Map<IEnumerable<CartDto>>(items);
        }

        CartDto ICartService.SearchCart(int id)
        {
            var Cart = Ct.GetCarts().FirstOrDefault(t=>t.CartId == id);
            return mapper.Map<CartDto>(Cart);
        }

        int ICartService.UpdateCart(CartDto dto)
        {
            var Cart = mapper.Map<Cart>(dto);

            if(Cart == null)
            {
                return 0;
            }
            return Ct.EditCart(Cart);
        }
    }
}