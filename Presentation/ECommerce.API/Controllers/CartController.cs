using ECommerce.Application.DTOs.Carts;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers;

[AllowAnonymous]
[Route("api/[controller]")]
[ApiController]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly IGuestTokenService _guestTokenService;

    public CartController(
        ICartService cartService,
        IGuestTokenService guestTokenService)
    {
        _cartService = cartService;
        _guestTokenService = guestTokenService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var (userId, guestToken) = GetCartOwner();

        var result = await _cartService.GetCartAsync(
            userId, guestToken);

        return Ok(result);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
        AddCartItemDto dto)
    {
        var (userId, guestToken) = GetCartOwner();

        await _cartService.AddItemAsync(
            userId, guestToken, dto);

        return NoContent();
    }

    [HttpPut("items/{id:guid}")]
    public async Task<IActionResult> UpdateItem(
        Guid id,
        UpdateCartItemDto dto)
    {
        var (userId, guestToken) = GetCartOwner();

        await _cartService.UpdateItemAsync(
            userId, guestToken, id, dto);

        return NoContent();
    }

    [HttpDelete("items/{id:guid}")]
    public async Task<IActionResult> RemoveItem(Guid id)
    {
        var (userId, guestToken) = GetCartOwner();

        await _cartService.RemoveItemAsync(
            userId, guestToken, id);

        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        var (userId, guestToken) = GetCartOwner();

        await _cartService.ClearCartAsync(
            userId, guestToken);

        return NoContent();
    }

    private (Guid? UserId, Guid? GuestToken) GetCartOwner()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var userIdValue = User.FindFirstValue("sub");

            if (!Guid.TryParse(userIdValue, out var userId))
                throw new UnauthorizedException("Invalid user authentication.");

            return (userId, null);
        }

        var guestToken = _guestTokenService.GetOrCreateToken();

        return (null, guestToken);
    }
}