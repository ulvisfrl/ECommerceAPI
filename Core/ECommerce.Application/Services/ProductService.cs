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

namespace ECommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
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

    public async Task<ProductResponseDto> GetByIdAsync(Guid id)
    {
        var product = await GetProductOrThrowAsync(id);

        if (!product.IsAvailable)
            throw new NotFoundException("Product not found.");

        return ProductConverter.ToDto(product);
    }

    public async Task<PagedResponse<ProductResponseDto>> GetAllAsync(
        Pagination pagination,
        ProductFilterDto filter,
        Sorting sorting)
    {
        IQueryable<Product> query = _productRepository.GetAll()
             .Include(x => x.Category)
             .Include(x => x.SubscriptionPlans)
             .Where(x => x.IsAvailable);

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();

            query = query.Where(x => x.Name.Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(filter.CategoryName))
        {
            var categoryName = filter.CategoryName.Trim();

            query = query.Where(x =>
                x.Category.Name.Contains(categoryName));
        }

        if (filter.MinPrice.HasValue)
            query = query.Where(x => x.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(x => x.Price <= filter.MaxPrice.Value);

        if (filter.ProductType.HasValue)
        {
            query = query.Where(x =>
                x.ProductType == filter.ProductType.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Platform))
        {
            var platform = filter.Platform.Trim();

            query = query.Where(x =>
                x.Platform != null &&
                x.Platform.Contains(platform));
        }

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

    public async Task<ProductResponseDto> UpdateAsync(
        Guid id,
        UpdateProductDto dto)
    {
        var product = await GetProductOrThrowAsync(id, true);

        var category = await GetCategoryOrThrowAsync(dto.CategoryId);

        ProductConverter.Update(product, dto);

        _productRepository.Update(product);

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

    private async Task<Product> GetProductOrThrowAsync(
        Guid id,
        bool tracking = false)
    {
        var product = await _productRepository.GetAll(tracking)
                  .Include(x => x.Category)
                  .Include(x => x.SubscriptionPlans)
                  .FirstOrDefaultAsync(x => x.Id == id);

        if (product is null)
            throw new NotFoundException("Product not found.");

        return product;
    }

    private async Task<Category> GetCategoryOrThrowAsync(Guid id)
    {
        var category = await _categoryRepository
            .GetAll()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (category is null)
            throw new NotFoundException("Category not found.");

        return category;
    }
}