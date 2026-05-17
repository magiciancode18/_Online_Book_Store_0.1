using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions d): base (d)
        {
            
        }

        public DbSet<User> Users {get;set;}
        public DbSet<Author> Authors {get;set;}
        public DbSet<Book> Books {get;set;}
        public DbSet<Cart> Carts {get;set;}
        public DbSet<CartItem> CartItems {get;set;}
        public DbSet<Order> Orders {get;set;}
        public DbSet<OrderItem> OrderItems {get;set;}
        public DbSet<Payment> Payments {get;set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.Cart)
                .WithOne(c => c.User)
                .HasForeignKey<Cart>(c => c.UserId);

            // User → Orders (One User = Many Orders)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Orders)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserId);

            // Author → Books (One Author = Many Books)
            modelBuilder.Entity<Author>()
                .HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId);

            // Cart → CartItems (One Cart = Many CartItems)
            modelBuilder.Entity<Cart>()
                .HasMany(c => c.CartItems)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.CartId);

            // Book → CartItems (One Book = Many CartItems)
            modelBuilder.Entity<Book>()
                .HasMany(b => b.CartItems)
                .WithOne(ci => ci.Book)
                .HasForeignKey(ci => ci.BookId);

            // Order → OrderItems (One Order = Many OrderItems)
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId);

            // Book → OrderItems (One Book = Many OrderItems)
            modelBuilder.Entity<Book>()
                .HasMany(b => b.OrderItems)
                .WithOne(oi => oi.Book)
                .HasForeignKey(oi => oi.BookId);

            // Order → Payment (One Order = One Payment)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Payment)
                .WithOne(p => p.Order)
                .HasForeignKey<Payment>(p => p.OrderId);
        }
    }
}