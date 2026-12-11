using ECommerce.Application.Common.Paginations;
using ECommerce.Application.DTOs.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(Guid userId, CreateOrderDto dto);
        Task<OrderResponseDto> GetOrderByAsync(Guid userId, Guid orderId);
        Task<List<OrderResponseDto>> GetMyOrderAsync(Guid userId);
        Task<PagedResponse<OrderResponseDto>> GetAllOrdersAsync(Pagination pagination);
        Task CancelOrderAsync(Guid userId, Guid orderId);
        Task UpdateOrderStatusAsync(Guid userId, UpdateOrderStatusDto dto);

    }
}
