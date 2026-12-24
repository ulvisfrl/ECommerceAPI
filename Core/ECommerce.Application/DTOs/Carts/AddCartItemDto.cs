
namespace ECommerce.Application.DTOs.Carts;

public class AddCartItemDto
{
    public Guid ProductId { get; set; }

    public Guid? SubscriptionPlanId { get; set; }

    public int Quantity { get; set; }
}
