using ECommerce.Application.DTOs.Carts;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Converters;

public static class CartItemConverter
{
    public static CartItem ToEntity(
        AddCartItemDto dto,
        Guid cartId)
    {
        return new CartItem
        {
            CartId = cartId,
            ProductId = dto.ProductId,
            Quantity = dto.Quantity
        };
    }

    public static CartItemResponseDto ToDto(CartItem entity)
    {
        return new CartItemResponseDto
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            ProductName = entity.Product.Name,
            UnitPrice = entity.Product.Price,
            ImageUrl = entity.Product.ImageUrl,
            Quantity = entity.Quantity,
            TotalPrice = entity.Product.Price * entity.Quantity
        };
    }

    public static void Update(
        CartItem entity,
        UpdateCartItemDto dto)
    {
        entity.Quantity = dto.Quantity;
    }
}