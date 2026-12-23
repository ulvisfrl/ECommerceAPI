using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Cart : BaseEntity
{
    public Guid? UserId { get; set; }

    public Guid? GuestToken { get; set; }

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}