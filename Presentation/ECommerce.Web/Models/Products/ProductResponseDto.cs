namespace ECommerce.Web.Models.Products;

public class ProductResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }

    public string? ImageUrl { get; set; }

    public int Stock { get; set; }

    public int ProductType { get; set; }

    public string? Platform { get; set; }


    public bool IsAvailable { get; set; }

    public Guid CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public List<SubscriptionPlanResponseDto> SubscriptionPlans { get; set; } = new();
}