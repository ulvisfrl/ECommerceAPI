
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
        var items = entity.CartItems
            .Select(CartItemConverter.ToDto)
            .ToList();

        return new CartResponseDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            Items = items,
            TotalQuantity = items.Sum(x => x.Quantity),
            TotalPrice = items.Sum(x => x.TotalPrice)
        };
    }
}
