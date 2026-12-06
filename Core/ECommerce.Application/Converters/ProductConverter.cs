using ECommerce.Application.DTOs.Products;
using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Converters
{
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
                CategoryId = dto.CategoryId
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
                CategoryName = entity.Category.Name,
                CategoryId = entity.CategoryId,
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
            entity.CategoryId = dto.CategoryId;
        }
    }
}
