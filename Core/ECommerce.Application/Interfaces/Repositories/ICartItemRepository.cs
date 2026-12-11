using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Repositories
{
    public interface ICartItemRepository : IRepository<CartItem>
    {
        Task<CartItem?> GetByCartAndProductIdAsync(Guid cartId, Guid productId, bool tracking = false);
        Task<CartItem?> GetByIdAndCartIdAsync(Guid id, Guid cartId, bool tracking = false);
        Task<List<CartItem>> GetByCartIdAsync(Guid cartId, bool tracking = false);
        Task<bool> IncreaseQuantityAsync(Guid cartItemId, int quantity);
        Task<bool> DecreaseQuantityAsync(Guid cartItemId, int quantity);
    }
}
