using ECommerce.Application.Common.Paginations;
using ECommerce.Application.Common.Sortings;
using ECommerce.Application.DTOs.Categories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<PagedResponse<CategoryResponseDto>> GetAllAsync(
            Pagination pagination, 
            CategoryFilterDto filter,
            Sorting sorting);
        Task<CategoryResponseDto> GetByIdAsync(Guid id);
        Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto);
        Task<CategoryResponseDto> UpdateAsync(Guid id, UpdateCategoryDto dto);
        Task DeleteAsync(Guid id);
    }
}
