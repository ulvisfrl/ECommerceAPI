using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Persistence.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ChangeStatusAsync(Guid orderId,OrderStatus currentStatus,OrderStatus newStatus)
        {
            var affectedRows = await GetAll()
                .Where(x => x.Id == orderId &&
                            x.Status == currentStatus)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, newStatus)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));

            return affectedRows > 0;
        }

        public async Task<Order?> GetOrderWithItemsAsync(Guid orderId, Guid userId, bool tracking = false)
        {
            return await GetAll(tracking)
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.UserId == userId && x.Id == orderId);
        }
    }
}
