using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;

public class Product : BaseEntity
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

    public Category Category { get; set; } = null!;

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public ICollection<SubscriptionPlan> SubscriptionPlans { get; set; }
        = new List<SubscriptionPlan>();
}