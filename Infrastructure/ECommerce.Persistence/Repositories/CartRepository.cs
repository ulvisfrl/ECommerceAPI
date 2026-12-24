using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Repositories;

public class CartRepository : Repository<Cart>, ICartRepository
{
    public CartRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Cart?> GetByOwnerAsync(
        Guid? userId,
        Guid? guestToken,
        bool tracking = false)
    {
        return await GetAll(tracking)
            .FirstOrDefaultAsync(x =>
                (userId.HasValue && x.UserId == userId) ||
                (guestToken.HasValue && x.GuestToken == guestToken));
    }

    public async Task<Cart?> GetCartWithItemsByOwnerAsync(
    Guid? userId,
    Guid? guestToken,
    bool tracking = false)
    {
        return await GetAll(tracking)
            .Include(x => x.CartItems)
                .ThenInclude(x => x.Product)
            .Include(x => x.CartItems)
                .ThenInclude(x => x.SubscriptionPlan)
            .FirstOrDefaultAsync(x =>
                (userId.HasValue && x.UserId == userId) ||
                (guestToken.HasValue && x.GuestToken == guestToken));
    }
}