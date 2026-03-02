using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;

namespace ECommerce.Application.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetOrdersByUserIdAsync(int userId);
        Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto orderDto);
    }

    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByUserIdAsync(int userId)
        {
            var orders = await _unitOfWork.Orders.FindAsync(o => o.UserId == userId);
            var orderList = System.Linq.Enumerable.ToList(orders);
            
            foreach (var order in orderList)
            {
                var items = await _unitOfWork.OrderItems.FindAsync(oi => oi.OrderId == order.Id);
                order.OrderItems = System.Linq.Enumerable.ToList(items);
                
                foreach (var item in order.OrderItems)
                {
                    item.Product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                }
            }

            return _mapper.Map<IEnumerable<OrderDto>>(orderList);
        }

        public async Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto orderDto)
        {
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = 0
            };

            var orderItemsToSave = new List<OrderItem>();

            if (orderDto.OrderItems != null)
            {
                foreach (var itemDto in orderDto.OrderItems)
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(itemDto.ProductId);
                
                if (product == null)
                    throw new Exception($"Product with ID {itemDto.ProductId} not found");

                if (product.Stock < itemDto.Quantity)
                    throw new Exception($"Insufficient stock for product '{product.Name}'. Available: {product.Stock}");

                // Deduct stock
                product.Stock -= itemDto.Quantity;
                _unitOfWork.Products.Update(product);

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = itemDto.Quantity,
                    Price = product.Price
                };

                order.TotalAmount += (product.Price * itemDto.Quantity);
                orderItemsToSave.Add(orderItem);
                }
            }

            order.OrderItems = orderItemsToSave;

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<OrderDto>(order);
        }
    }
}
