using ECommerce.Application.Common.Paginations;
using ECommerce.Application.Common.Sortings;
using ECommerce.Application.Converters;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services
{
    public class ProductService : IProductService
    {
        readonly IProductRepository _productRepository;
        readonly ICategoryRepository _categoryRepository;
        readonly IUnitOfWork _unitOfWork;

        public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
        {
            var category = await GetCategoryOrThrowAsync(dto.CategoryId);

            var product = ProductConverter.ToEntity(dto);

            await _productRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            product.Category = category;

            return ProductConverter.ToDto(product);
        }

        public async Task DeleteAsync(Guid id)
        {
            var product = await GetProductOrThrowAsync(id, true);
            _productRepository.Delete(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<PagedResponse<ProductResponseDto>> GetAllAsync(Pagination pagination, ProductFilterDto filter, Sorting sorting)
        {
            IQueryable<Product> query = _productRepository.GetAll().Include(x => x.Category);

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                var name = filter.Name.Trim();
                query = query.Where(x => x.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(filter.CategoryName))
            {
                var categoryName = filter.CategoryName.Trim();

                query = query.Where(x => x.Category.Name.Contains(categoryName));
            }

            if (filter.MinPrice.HasValue)
                query = query.Where(x => x.Price >= filter.MinPrice);

            if (filter.MaxPrice.HasValue)
                query = query.Where(x => x.Price <= filter.MaxPrice);


            query = sorting.SortBy?.ToLower() switch
            {
                "price" => sorting.IsDescending
                ? query.OrderByDescending(x => x.Price).ThenBy(x => x.Id)
                : query.OrderBy(x => x.Price).ThenBy(x => x.Id),
                "name" => sorting.IsDescending
                ? query.OrderByDescending(x => x.Name).ThenBy(x => x.Id)
                : query.OrderBy(x => x.Name).ThenBy(x => x.Id),
                "createdat" => sorting.IsDescending
                ? query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
                : query.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id),
                _ => query.OrderBy(x => x.Name).ThenBy(x => x.Id)
            };


            var totalCount = await query.CountAsync();

            var products = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResponse<ProductResponseDto>
            {
                Items = products.Select(ProductConverter.ToDto).ToList(),
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<ProductResponseDto> GetByIdAsync(Guid id)
        {
            var product = await GetProductOrThrowAsync(id);

            return ProductConverter.ToDto(product);
        }

        public async Task<ProductResponseDto> UpdateAsync(Guid id, UpdateProductDto dto)
        {
            var product = await GetProductOrThrowAsync(id, true);
            var category = await GetCategoryOrThrowAsync(dto.CategoryId);

            ProductConverter.Update(product, dto);
            _productRepository.Update(product);
            await _unitOfWork.SaveChangesAsync();

            product.Category = category;

            return ProductConverter.ToDto(product);
        }


        private async Task<Product> GetProductOrThrowAsync(Guid id, bool tracking = false)
        {
            var product = await _productRepository
                .GetAll(tracking)
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product is null)
                throw new NotFoundException("Product not found.");

            return product;
        }

        private async Task<Category> GetCategoryOrThrowAsync(Guid id, bool tracking = false)
        {
            var category = await _categoryRepository
                .GetAll(tracking)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (category is null)
                throw new NotFoundException("Category not found");

            return category;
        }
    }
}
