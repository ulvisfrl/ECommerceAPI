using ECommerce.Domain.Enums;

public class ProductResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }

    public string? ImageUrl { get; set; }

    public int Stock { get; set; }

    public ProductType ProductType { get; set; }

    public string? Platform { get; set; }

    public bool IsAvailable { get; set; }

    public Guid CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public List<SubscriptionPlanResponseDto> SubscriptionPlans { get; set; }
        = new();

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}