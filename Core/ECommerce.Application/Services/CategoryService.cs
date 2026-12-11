using ECommerce.Application.Common.Paginations;
using ECommerce.Application.Common.Sortings;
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

        public async Task<PagedResponse<CategoryResponseDto>> GetAllAsync(
            Pagination pagination,
            CategoryFilterDto filter,
            Sorting sorting)
        {
            var query = _categoryRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                query = query.Where(x => x.Name.ToLower().Contains(filter.Name.Trim().ToLower()));
            }

            query = sorting.SortBy?.ToLower() switch
            {
                "name" => sorting.IsDescending
                ? query.OrderByDescending(x => x.Name).ThenBy(x => x.Id)
                : query.OrderBy(x => x.Name).ThenBy(x => x.Id),
                "createdat" => sorting.IsDescending
                ? query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
                : query.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id),
                _ => query.OrderBy(x => x.Name).ThenBy(x => x.Id)
            };

            var totalCount = await query.CountAsync();

            var categories = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResponse<CategoryResponseDto>
            {
                Items = categories.Select(CategoryConverter.ToDto).ToList(),
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalCount = totalCount
            };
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
