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

        public async Task<List<ProductResponseDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAll().Include(x => x.Category).ToListAsync();

            return products.Select(ProductConverter.ToDto).ToList();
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
