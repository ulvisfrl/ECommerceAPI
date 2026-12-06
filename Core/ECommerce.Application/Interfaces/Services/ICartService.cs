using ECommerce.Application.DTOs.Carts;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Services
{
    public interface ICartService
    {
        Task<CartResponseDto> GetCartAsync(Guid userId);
        Task AddItemAsync(Guid userId, AddCartItemDto dto);
        Task UpdateItemAsync(Guid userId, Guid itemId, UpdateCartItemDto dto);
        Task RemoveItemAsync(Guid userId, Guid itemId);
        Task ClearCartAsync(Guid userId);
    }
}
