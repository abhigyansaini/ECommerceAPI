using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Domain.Common;

namespace ECommerce.Application.Services
{
    public interface IProductService
    {
        Task<PagedList<ProductDto>> GetProductsAsync(PaginationParameters paginationParams, int? categoryId = null);
        Task<ProductDto> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(CreateProductDto productDto);
        Task UpdateProductAsync(UpdateProductDto productDto);
        Task DeleteProductAsync(int id);
    }

    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
        }

        public async Task<PagedList<ProductDto>> GetProductsAsync(PaginationParameters paginationParams, int? categoryId = null)
        {
            string cacheKey = $"products_page_{paginationParams.PageNumber}_size_{paginationParams.PageSize}_cat_{categoryId}";
            
            var cachedProducts = await _cacheService.GetAsync<PagedList<ProductDto>>(cacheKey);
            if (cachedProducts != null)
            {
                return cachedProducts;
            }

            var query = await _unitOfWork.Products.GetAllAsync();
            var productList = System.Linq.Enumerable.ToList(query);

            if (categoryId.HasValue)
            {
                productList = System.Linq.Enumerable.ToList(System.Linq.Enumerable.Where(productList, p => p.CategoryId == categoryId.Value));
            }

            var count = productList.Count;
            var items = System.Linq.Enumerable.ToList(System.Linq.Enumerable.Take(System.Linq.Enumerable.Skip(productList, (paginationParams.PageNumber - 1) * paginationParams.PageSize), paginationParams.PageSize));

            // Eager loading Category manually since it's an in-memory test implementation for simplicity here
            // In a real scenario, the repository should provide an IQueryable or Include capabilities
            foreach (var item in items)
            {
                if (item.Category == null)
                {
                    var cat = await _unitOfWork.Categories.GetByIdAsync(item.CategoryId);
                    if (cat != null) item.Category = cat;
                }
            }

            var productDtos = _mapper.Map<List<ProductDto>>(items);
            var pagedList = new PagedList<ProductDto>(productDtos, count, paginationParams.PageNumber, paginationParams.PageSize);

            await _cacheService.SetAsync(cacheKey, pagedList, TimeSpan.FromMinutes(10));

            return pagedList;
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            string cacheKey = $"product_{id}";
            var cachedProduct = await _cacheService.GetAsync<ProductDto>(cacheKey);
            
            if (cachedProduct != null)
            {
                return cachedProduct;
            }

            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) throw new Exception("Product not found");

            if (product.Category == null)
            {
                var cat = await _unitOfWork.Categories.GetByIdAsync(product.CategoryId);
                if (cat != null) product.Category = cat;
            }

            var productDto = _mapper.Map<ProductDto>(product);
            await _cacheService.SetAsync(cacheKey, productDto, TimeSpan.FromMinutes(10));
            
            return productDto;
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.CompleteAsync();
            await InvalidateProductsCacheAsync();
            
            return _mapper.Map<ProductDto>(product);
        }

        public async Task UpdateProductAsync(UpdateProductDto productDto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productDto.Id);
            if (product == null) throw new Exception("Product not found");

            _mapper.Map(productDto, product);
            _unitOfWork.Products.Update(product);
            await _unitOfWork.CompleteAsync();
            await InvalidateProductsCacheAsync();
            await _cacheService.RemoveAsync($"product_{productDto.Id}");
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) throw new Exception("Product not found");

            _unitOfWork.Products.Remove(product);
            await _unitOfWork.CompleteAsync();
            await InvalidateProductsCacheAsync();
            await _cacheService.RemoveAsync($"product_{id}");
        }

        private async Task InvalidateProductsCacheAsync()
        {
            // Simple blanket invalidation. In production, consider pattern matching or tag based invalidation
            // Since StackExchange.Redis doesn't support wildcards trivially without KEYS, 
            // a robust approach uses a custom Cache Service abstraction. 
            // For now, we omit complex invalidation and assume short TTLs or targeted removals.
            await Task.CompletedTask;
        }
    }
}
