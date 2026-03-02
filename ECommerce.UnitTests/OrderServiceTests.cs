using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Moq;
using Xunit;
using ECommerce.Application.DTOs;
using ECommerce.Application.Mappings;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;

namespace ECommerce.UnitTests.Application
{
    public class OrderServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUoW;
        private readonly IMapper _mapper;
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            _mockUoW = new Mock<IUnitOfWork>();
            
            var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            _mapper = mapperConfig.CreateMapper();

            _orderService = new OrderService(_mockUoW.Object, _mapper);
        }

        [Fact]
        public async Task CreateOrderAsync_ValidOrder_Succeeds()
        {
            // Arrange
            int userId = 1;
            var createOrderDto = new CreateOrderDto
            {
                OrderItems = new List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto { ProductId = 1, Quantity = 2 }
                }
            };

            var product = new Product { Id = 1, Name = "Test Product", Stock = 5, Price = 100m };

            _mockUoW.Setup(u => u.Products.GetByIdAsync(1)).ReturnsAsync(product);
            _mockUoW.Setup(u => u.Orders.AddAsync(It.IsAny<Order>())).Returns(Task.CompletedTask);
            _mockUoW.Setup(u => u.CompleteAsync()).ReturnsAsync(1);

            // Act
            var result = await _orderService.CreateOrderAsync(userId, createOrderDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userId, result.UserId);
            Assert.Equal(200m, result.TotalAmount);
            Assert.Equal(3, product.Stock); // Verified stock deduction
            _mockUoW.Verify(u => u.Products.Update(product), Times.Once);
            _mockUoW.Verify(u => u.Orders.AddAsync(It.IsAny<Order>()), Times.Once);
        }

        [Fact]
        public async Task CreateOrderAsync_InsufficientStock_ThrowsException()
        {
            // Arrange
            int userId = 1;
            var createOrderDto = new CreateOrderDto
            {
                OrderItems = new List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto { ProductId = 1, Quantity = 10 } // Requesting 10
                }
            };

            var product = new Product { Id = 1, Name = "Test Product", Stock = 5, Price = 100m }; // Only 5 in stock

            _mockUoW.Setup(u => u.Products.GetByIdAsync(1)).ReturnsAsync(product);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => _orderService.CreateOrderAsync(userId, createOrderDto));
            Assert.Contains("Insufficient stock", ex.Message);
            
            _mockUoW.Verify(u => u.Products.Update(It.IsAny<Product>()), Times.Never);
            _mockUoW.Verify(u => u.Orders.AddAsync(It.IsAny<Order>()), Times.Never);
        }
    }
}
