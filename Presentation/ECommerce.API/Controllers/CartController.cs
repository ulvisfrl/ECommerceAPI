using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Carts;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [Authorize(Roles = RoleConstants.User)]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var result = await _cartService
                .GetCartAsync(userId);

            return Ok(result);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItem(
            AddCartItemDto dto)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            await _cartService.AddItemAsync(userId, dto);

            return NoContent();
        }

        [HttpPut("items/{id:guid}")]
        public async Task<IActionResult> UpdateItem(
            Guid id, UpdateCartItemDto dto)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            await _cartService.UpdateItemAsync(
                userId, id, dto);

            return NoContent();
        }

        [HttpDelete("items/{id:guid}")]
        public async Task<IActionResult> RemoveItem(Guid id)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            await _cartService.RemoveItemAsync(userId, id);

            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            await _cartService.ClearCartAsync(userId);

            return NoContent();
        }

        private bool TryGetUserId(out Guid userId)
        {
            return Guid.TryParse(
                User.FindFirstValue("sub"), out userId);
        }
    }
}