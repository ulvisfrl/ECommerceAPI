using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;

public class SubscriptionPlan : BaseEntity
{
    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int DurationMonths { get; set; }

    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
}