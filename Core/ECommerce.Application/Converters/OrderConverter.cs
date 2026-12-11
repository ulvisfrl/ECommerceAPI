using ECommerce.Application.DTOs.Orders;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;

namespace ECommerce.Application.Converters;

public static class OrderConverter
{
    public static Order ToEntity(
        CreateOrderDto dto,
        Guid userId,
        Cart cart)
    {
        var items = cart.CartItems
            .Select(OrderItemConverter.ToEntity)
            .ToList();

        return new Order
        {
            UserId = userId,
            Address = dto.Address.Trim(),
            Status = OrderStatus.Pending,
            TotalPrice = items.Sum(x => x.UnitPrice * x.Quantity),
            OrderItems = items
        };
    }

    public static OrderResponseDto ToDto(Order entity)
    {
        return new OrderResponseDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            Address = entity.Address,
            Status = entity.Status,
            TotalPrice = entity.TotalPrice,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            Items = entity.OrderItems
                .Select(OrderItemConverter.ToDto)
                .ToList()
        };
    }
}