
namespace ECommerce.Application.DTOs.Carts;

public class CartItemResponseDto
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid? SubscriptionPlanId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? SubscriptionPlanName { get; set; }

    public int? DurationMonths { get; set; }

    public decimal UnitPrice { get; set; }

    public string? ImageUrl { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }
}
