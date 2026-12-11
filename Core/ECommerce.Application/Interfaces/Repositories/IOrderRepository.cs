using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Repositories
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<Order?> GetOrderWithItemsAsync(Guid orderId, Guid userId, bool tracking = false);
        Task<bool> ChangeStatusAsync(Guid orderId, OrderStatus currentStatus, OrderStatus newStatus);
    }
}
