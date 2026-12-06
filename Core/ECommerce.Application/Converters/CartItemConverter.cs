using ECommerce.Application.DTOs.Carts;
using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Converters
{
    public static class CartItemConverter
    {
        public static CartItem ToEntity(AddCartItemDto dto, Guid cartId)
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
                Quantity = entity.Quantity,
                UnitPrice = entity.Product.Price,
                TotalPrice = entity.Product.Price * entity.Quantity
            };
        }

        public static void Update(CartItem entity, UpdateCartItemDto dto)
        {
            entity.Quantity = dto.Quantity;
        }
    }
}
