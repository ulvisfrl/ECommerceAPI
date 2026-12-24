namespace ECommerce.Web.Models.Carts;

public class AddCartItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public Guid? SubscriptionPlanId { get; set; }

}