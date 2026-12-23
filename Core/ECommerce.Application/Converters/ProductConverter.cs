using ECommerce.Application.DTOs.Products;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Converters;

public static class ProductConverter
{
    public static Product ToEntity(CreateProductDto dto)
    {
        return new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            ImageUrl = dto.ImageUrl,
            ProductType = dto.ProductType,
            Platform = dto.Platform,
            SubscriptionDurationMonths = dto.SubscriptionDurationMonths,
            CategoryId = dto.CategoryId,
            IsAvailable = true
        };
    }

    public static ProductResponseDto ToDto(Product entity)
    {
        return new ProductResponseDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Price = entity.Price,
            Stock = entity.Stock,
            ImageUrl = entity.ImageUrl,
            ProductType = entity.ProductType,
            Platform = entity.Platform,
            SubscriptionDurationMonths = entity.SubscriptionDurationMonths,
            IsAvailable = entity.IsAvailable,
            CategoryId = entity.CategoryId,
            CategoryName = entity.Category.Name,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    public static void Update(Product entity, UpdateProductDto dto)
    {
        entity.Name = dto.Name.Trim();
        entity.Description = dto.Description;
        entity.Price = dto.Price;
        entity.Stock = dto.Stock;
        entity.ImageUrl = dto.ImageUrl;
        entity.ProductType = dto.ProductType;
        entity.Platform = dto.Platform;
        entity.SubscriptionDurationMonths = dto.SubscriptionDurationMonths;
        entity.CategoryId = dto.CategoryId;
        entity.IsAvailable = dto.IsAvailable;
    }
}