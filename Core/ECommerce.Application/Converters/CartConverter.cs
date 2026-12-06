using ECommerce.Application.DTOs.Carts;
using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Converters
{
    public static class CartConverter
    {
        public static Cart ToEntity(Guid userId)
        {
            return new Cart
            {
                UserId = userId,
            };
        }

        public static CartResponseDto ToDto(Cart entity)
        {
            return new CartResponseDto
            {
                Id = entity.Id,
                UserId = entity.UserId,
                Items = entity.CartItems.Select(CartItemConverter.ToDto).ToList(),
                TotalQuantity = entity.CartItems.Sum(x => x.Quantity),
                TotalPrice = entity.CartItems.Sum(x => x.Product.Price * x.Quantity),
            };
        }

    }
}
