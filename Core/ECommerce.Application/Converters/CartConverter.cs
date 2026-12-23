using ECommerce.Application.DTOs.Carts;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Converters;

public static class CartConverter
{
    public static Cart ToEntity(Guid? userId, Guid? guestToken)
    {
        return new Cart
        {
            UserId = userId,
            GuestToken = guestToken
        };
    }

    public static CartResponseDto ToDto(Cart entity)
    {
        return new CartResponseDto
        {
            Id = entity.Id,
            UserId = entity.UserId,

            Items = entity.CartItems
                .Select(CartItemConverter.ToDto)
                .ToList(),

            TotalQuantity = entity.CartItems.Sum(x => x.Quantity),

            TotalPrice = entity.CartItems.Sum(
                x => x.Product.Price * x.Quantity
            )
        };
    }
}