using ECommerce.Domain.Enums;

public class CreateProductDto
{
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

    public List<CreateSubscriptionPlanDto> SubscriptionPlans { get; set; }
        = new();
}