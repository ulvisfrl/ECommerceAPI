using ECommerce.Application.Common;
using ECommerce.Application.Common.Paginations;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    [Authorize(Roles = RoleConstants.User)]
    public async Task<IActionResult> Create(CreateOrderDto dto)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _orderService
            .CreateOrderAsync(userId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet("my-orders")]
    [Authorize(Roles = RoleConstants.User)]
    public async Task<IActionResult> GetMyOrders()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _orderService
            .GetMyOrderAsync(userId);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = RoleConstants.User)]
    public async Task<IActionResult> GetById(Guid id)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _orderService
            .GetOrderByAsync(userId, id);

        return Ok(result);
    }

    [HttpPatch("{id:guid}/cancel")]
    [Authorize(Roles = RoleConstants.User)]
    public async Task<IActionResult> Cancel(Guid id)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        await _orderService.CancelOrderAsync(userId, id);

        return NoContent();
    }

    [HttpGet]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<IActionResult> GetAll([FromQuery] Pagination pagination)
    {
        var orders = await _orderService.GetAllOrdersAsync(pagination);

        return Ok(orders);
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<IActionResult> UpdateStatus(
        Guid id, UpdateOrderStatusDto dto)
    {
        await _orderService.UpdateOrderStatusAsync(id, dto);

        return NoContent();
    }

    private bool TryGetUserId(out Guid userId)
    {
        return Guid.TryParse(
            User.FindFirstValue("sub"), out userId);
    }
}