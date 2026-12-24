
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
            SubscriptionPlanId = dto.SubscriptionPlanId,
            Quantity = dto.Quantity
        };
    }

    public static CartItemResponseDto ToDto(CartItem entity)
    {
        var unitPrice =
            entity.SubscriptionPlan?.DiscountPrice
            ?? entity.SubscriptionPlan?.Price
            ?? entity.Product.DiscountPrice
            ?? entity.Product.Price;

        return new CartItemResponseDto
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            ProductName = entity.Product.Name,
            SubscriptionPlanId = entity.SubscriptionPlanId,
            SubscriptionPlanName = entity.SubscriptionPlan is null
                ? null
                : $"{entity.Product.Name} - {entity.SubscriptionPlan.DurationMonths} ay",
            DurationMonths = entity.SubscriptionPlan?.DurationMonths,
            UnitPrice = unitPrice,
            ImageUrl = entity.Product.ImageUrl,
            Quantity = entity.Quantity,
            TotalPrice = unitPrice * entity.Quantity
        };
    }

    public static void Update(
        CartItem entity,
        UpdateCartItemDto dto)
    {
        entity.Quantity = dto.Quantity;
    }
}
