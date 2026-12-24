
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers;

[AllowAnonymous]
[Route("api/[controller]")]
[ApiController]
public class CheckoutController : ControllerBase
{
    private readonly ICheckoutService _checkoutService;
    private readonly IGuestTokenService _guestTokenService;

    public CheckoutController(
        ICheckoutService checkoutService,
        IGuestTokenService guestTokenService)
    {
        _checkoutService = checkoutService;
        _guestTokenService = guestTokenService;
    }

    [HttpGet("product/{productId:guid}")]
    public async Task<IActionResult> GetProductCheckout(Guid productId)
    {
        var result = await _checkoutService.GetProductCheckoutAsync(productId);

        return Ok(result);
    }

    [HttpGet("cart")]
    public async Task<IActionResult> GetCartCheckout()
    {
        var owner = GetCartOwner();

        var result = await _checkoutService.GetCartCheckoutAsync(
            owner.UserId,
            owner.GuestToken);

        return Ok(result);
    }

    private (Guid? UserId, Guid? GuestToken) GetCartOwner()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var userIdValue = User.FindFirstValue("sub");

            if (!Guid.TryParse(userIdValue, out var userId))
                throw new UnauthorizedException(
                    "Invalid user authentication.");

            return (userId, null);
        }

        var guestToken = _guestTokenService.GetOrCreateToken();

        return (null, guestToken);
    }
}
