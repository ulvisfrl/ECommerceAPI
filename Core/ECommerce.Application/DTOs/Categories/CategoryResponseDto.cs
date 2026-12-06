using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Categories
{
    public   class CategoryResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
