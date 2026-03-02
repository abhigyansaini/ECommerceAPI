using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ECommerce.Domain.Entities;

namespace ECommerce.Infrastructure.Data
{
    public static class ContextSeed
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Books" },
                new Category { Id = 3, Name = "Clothing" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product 
                { 
                    Id = 1, 
                    Name = "Laptop", 
                    Description = "High performance laptop", 
                    Price = 1200.00m, 
                    Stock = 10, 
                    CategoryId = 1 
                },
                new Product 
                { 
                    Id = 2, 
                    Name = "Smartphone", 
                    Description = "Latest model smartphone", 
                    Price = 800.00m, 
                    Stock = 20, 
                    CategoryId = 1 
                },
                new Product 
                { 
                    Id = 3, 
                    Name = "Clean Architecture Book", 
                    Description = "A Craftsman's Guide to Software Structure and Design", 
                    Price = 45.00m, 
                    Stock = 50, 
                    CategoryId = 2 
                }
            );
        }
    }
}
