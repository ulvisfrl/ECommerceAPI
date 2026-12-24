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
            DiscountPrice = dto.DiscountPrice,
            Stock = dto.Stock,
            ImageUrl = dto.ImageUrl,
            ProductType = dto.ProductType,
            Platform = dto.Platform,
            CategoryId = dto.CategoryId,
            IsAvailable = true,

            SubscriptionPlans = dto.SubscriptionPlans.Select(plan =>
                new SubscriptionPlan
                {
                    DurationMonths = plan.DurationMonths,
                    Price = plan.Price
                }).ToList()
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
            DiscountPrice = entity.DiscountPrice,
            Stock = entity.Stock,
            ImageUrl = entity.ImageUrl,
            ProductType = entity.ProductType,
            Platform = entity.Platform,
            IsAvailable = entity.IsAvailable,
            CategoryId = entity.CategoryId,
            CategoryName = entity.Category.Name,

            SubscriptionPlans = entity.SubscriptionPlans.Select(plan =>
                new SubscriptionPlanResponseDto
                {
                    Id = plan.Id,
                    DurationMonths = plan.DurationMonths,
                    Price = plan.Price
                }).ToList(),

            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    public static void Update(Product entity, UpdateProductDto dto)
    {
        entity.Name = dto.Name.Trim();
        entity.Description = dto.Description;
        entity.Price = dto.Price;
        entity.DiscountPrice = dto.DiscountPrice;
        entity.Stock = dto.Stock;
        entity.ImageUrl = dto.ImageUrl;
        entity.ProductType = dto.ProductType;
        entity.Platform = dto.Platform;
        entity.CategoryId = dto.CategoryId;
        entity.IsAvailable = dto.IsAvailable;
    }
}