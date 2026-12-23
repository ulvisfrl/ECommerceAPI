using ECommerce.Domain.Enums;

namespace ECommerce.Application.DTOs.Products;

public class ProductFilterDto
{
    public string? Name { get; set; }

    public string? CategoryName { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public ProductType? ProductType { get; set; }

    public string? Platform { get; set; }
}