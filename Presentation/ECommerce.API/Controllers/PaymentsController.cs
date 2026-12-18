using ECommerce.Application.DTOs.Payments;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment(CreatePaymentDto dto)
        {
            var userId = GetUserId();

            var result = await _paymentService.CreatePaymentAsync(
                userId, dto);

            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpPost("{paymentId:guid}/simulate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SimulatePayment(Guid paymentId, [FromQuery] bool isSuccessful)
        {
            var result = await _paymentService.SimulatePaymentAsync(
                paymentId, isSuccessful);

            return Ok(result);
        }

        private Guid GetUserId()
        {
            var userIdValue =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!Guid.TryParse(userIdValue, out var userId))
                throw new UnauthorizedException("Invalid user.");

            return userId;
        }
    }
}