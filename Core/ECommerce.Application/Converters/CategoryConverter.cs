using ECommerce.Application.DTOs.Categories;
using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Converters
{
    public static class CategoryConverter
    {
        public static Category ToEntity(CreateCategoryDto dto)
        {
            return new Category
            {
                Name = dto.Name.Trim(),
                Description = dto.Description
            };
        }

        public static CategoryResponseDto ToDto(Category entity)
        {
            return new CategoryResponseDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public static void Update(Category entity, UpdateCategoryDto dto)
        {
            entity.Name = dto.Name.Trim();
            entity.Description = dto.Description;
        }
    }
}
