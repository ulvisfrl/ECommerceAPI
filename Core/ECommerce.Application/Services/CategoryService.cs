using ECommerce.Application.Converters;
using ECommerce.Application.DTOs.Categories;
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
    public class CategoryService : ICategoryService
    {
        readonly ICategoryRepository _categoryRepository;
        readonly IUnitOfWork _unitOfWork;

        public CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
        {
            var exists = await _categoryRepository.ExistsByNameAsync(dto.Name.Trim());

            if (exists)
                throw new ConflictException("Category already exists.");

            var category = CategoryConverter.ToEntity(dto);

            await _categoryRepository.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return CategoryConverter.ToDto(category);
        }

        public async Task DeleteAsync(Guid id)
        {
            var category = await GetCategoryOrThrowAsync(id, true);

            _categoryRepository.Delete(category);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<CategoryResponseDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAll().ToListAsync();

            return categories.Select(CategoryConverter.ToDto).ToList();
        }

        public async Task<CategoryResponseDto> GetByIdAsync(Guid id)
        {
            var category = await GetCategoryOrThrowAsync(id, false);

            return CategoryConverter.ToDto(category);
        }

        public async Task<CategoryResponseDto> UpdateAsync(Guid id, UpdateCategoryDto dto)
        {
            var category = await GetCategoryOrThrowAsync(id, true);

            var exists = await _categoryRepository.ExistsByNameAsync(dto.Name.Trim(), id);

            if (exists)
                throw new ConflictException("Category already exists");

            CategoryConverter.Update(category, dto);
            _categoryRepository.Update(category);
            await _unitOfWork.SaveChangesAsync();

            return CategoryConverter.ToDto(category);
        }

        private async Task<Category> GetCategoryOrThrowAsync(Guid id, bool tracking = false)
        {
            var category = await _categoryRepository.GetByIdAsync(id, tracking);

            if (category is null)
                throw new NotFoundException("Category not found.");

            return category;
        }
    }
}
