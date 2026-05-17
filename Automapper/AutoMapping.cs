using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Backend.Dto;
using Backend.Models;

namespace Backend.Automapper
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // Maps User (Entity) to UserDto
            CreateMap< RegisterDto , User>();
            CreateMap<LoginDto , User>();
            CreateMap<AuthorDto , Author>();
            CreateMap<Author , AuthorDto>();
            CreateMap<BookDto , Book>();
            CreateMap<Book, BookDto>();
            CreateMap<Cart,CartDto>();
            CreateMap<CartDto, Cart>();
            CreateMap<Order, OrderDto>();
            CreateMap<OrderDto , Order>();
            CreateMap<Payment , PaymentDto>();
            CreateMap<PaymentDto , Payment>();
        }
    }
}