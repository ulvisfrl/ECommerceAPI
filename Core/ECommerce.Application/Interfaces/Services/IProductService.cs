using ECommerce.Application.Common.Paginations;
using ECommerce.Application.Common.Sortings;
using ECommerce.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<PagedResponse<ProductResponseDto>> GetAllAsync(Pagination pagination, ProductFilterDto filter, Sorting sorting);
        Task<ProductResponseDto> GetByIdAsync(Guid id);
        Task<ProductResponseDto> CreateAsync(CreateProductDto dto);
        Task<ProductResponseDto> UpdateAsync(Guid id, UpdateProductDto dto);
        Task DeleteAsync(Guid id);
    }
}
