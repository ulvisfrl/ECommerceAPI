using ECommerce.Application.DTOs.Carts;

namespace ECommerce.Application.Interfaces.Services;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(
        Guid? userId,
        Guid? guestToken);

    Task AddItemAsync(
        Guid? userId,
        Guid? guestToken,
        AddCartItemDto dto);

    Task UpdateItemAsync(
        Guid? userId,
        Guid? guestToken,
        Guid itemId,
        UpdateCartItemDto dto);

    Task RemoveItemAsync(
        Guid? userId,
        Guid? guestToken,
        Guid itemId);

    Task ClearCartAsync(
        Guid? userId,
        Guid? guestToken);
}