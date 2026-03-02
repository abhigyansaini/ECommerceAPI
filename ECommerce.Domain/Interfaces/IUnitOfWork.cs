using System;
using System.Threading.Tasks;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Product> Products { get; }
        IRepository<Category> Categories { get; }
        IRepository<Order> Orders { get; }
        IRepository<User> Users { get; }
        IRepository<OrderItem> OrderItems { get; }
        
        Task<int> CompleteAsync();
    }
}
