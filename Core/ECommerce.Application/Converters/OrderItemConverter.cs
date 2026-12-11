using ECommerce.Application.DTOs.Orders;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Converters;

public static class OrderItemConverter
{
    public static OrderItem ToEntity(CartItem cartItem)
    {
        return new OrderItem
        {
            ProductId = cartItem.ProductId,
            ProductName = cartItem.Product.Name,
            UnitPrice = cartItem.Product.Price,
            Quantity = cartItem.Quantity
        };
    }

    public static OrderItemResponseDto ToDto(OrderItem entity)
    {
        return new OrderItemResponseDto
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            ProductName = entity.ProductName,
            UnitPrice = entity.UnitPrice,
            Quantity = entity.Quantity,
            TotalPrice = entity.UnitPrice * entity.Quantity
        };
    }
}