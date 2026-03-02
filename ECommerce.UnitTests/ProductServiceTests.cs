using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AutoMapper;
using Moq;
using Xunit;
using ECommerce.Application.DTOs;
using ECommerce.Application.Mappings;
using ECommerce.Application.Services;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;

namespace ECommerce.UnitTests.Application
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUoW;
        private readonly Mock<ICacheService> _mockCache;
        private readonly IMapper _mapper;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockUoW = new Mock<IUnitOfWork>();
            _mockCache = new Mock<ICacheService>();
            
            var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            _mapper = mapperConfig.CreateMapper();

            _productService = new ProductService(_mockUoW.Object, _mapper, _mockCache.Object);
        }

        [Fact]
        public async Task GetProductByIdAsync_ReturnsProduct_WhenExists()
        {
            // Arrange
            int productId = 1;
            var category = new Category { Id = 1, Name = "Test Category" };
            var product = new Product { Id = productId, Name = "Test Product", CategoryId = 1, Category = category };

            _mockCache.Setup(c => c.GetAsync<ProductDto>(It.IsAny<string>()))
                      .ReturnsAsync((ProductDto)null);

            _mockUoW.Setup(u => u.Products.GetByIdAsync(productId))
                    .ReturnsAsync(product);

            // Act
            var result = await _productService.GetProductByIdAsync(productId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
            Assert.Equal("Test Category", result.CategoryName);
            
            _mockCache.Verify(c => c.SetAsync(It.IsAny<string>(), It.IsAny<ProductDto>(), It.IsAny<TimeSpan?>()), Times.Once);
        }

        [Fact]
        public async Task CreateProductAsync_ValidProduct_CreatesAndReturnsDto()
        {
            // Arrange
            var createDto = new CreateProductDto { Name = "New Product", CategoryId = 1, Price = 100, Stock = 10 };
            var expectedProduct = new Product { Id = 1, Name = "New Product", CategoryId = 1, Price = 100, Stock = 10 };

            _mockUoW.Setup(u => u.Products.AddAsync(It.IsAny<Product>())).Callback<Product>(p => p.Id = 1).Returns(Task.CompletedTask);
            _mockUoW.Setup(u => u.CompleteAsync()).ReturnsAsync(1);

            // Act
            var result = await _productService.CreateProductAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("New Product", result.Name);
            _mockUoW.Verify(u => u.Products.AddAsync(It.IsAny<Product>()), Times.Once);
            _mockUoW.Verify(u => u.CompleteAsync(), Times.Once);
        }
    }
}
