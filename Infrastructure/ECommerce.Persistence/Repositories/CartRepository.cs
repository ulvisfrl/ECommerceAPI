using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Persistence.Repositories
{
    public class CartRepository : Repository<Cart>, ICartRepository
    {
        public CartRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Cart?> GetByUserIdAsync(Guid userId, bool tracking = false)
        {
            return await GetAll(tracking).FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task<Cart?> GetCartWithItemsAsync(Guid userId, bool tracking = false)
        {
            return await GetAll(tracking)
                .Include(x => x.CartItems)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }
    }
}
