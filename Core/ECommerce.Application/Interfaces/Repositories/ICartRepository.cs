using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Repositories
{
    public interface ICartRepository : IRepository<Cart>
    {
        Task<Cart?> GetByUserIdAsync(Guid userId, bool tracking = false);
        Task<Cart?> GetCartWithItemsAsync(Guid userId, bool tracking = false);
    }
}
