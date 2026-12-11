using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Repositories
{
    public class CartItemRepository
        : Repository<CartItem>, ICartItemRepository
    {
        public CartItemRepository(AppDbContext context)
            : base(context)
        {
        }

        public async Task<CartItem?> GetByCartAndProductIdAsync(
            Guid cartId, Guid productId, bool tracking = false)
        {
            return await GetAll(tracking)
                .FirstOrDefaultAsync(x =>
                    x.CartId == cartId &&
                    x.ProductId == productId);
        }

        public async Task<CartItem?> GetByIdAndCartIdAsync(
            Guid id, Guid cartId, bool tracking = false)
        {
            return await GetAll(tracking)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.CartId == cartId);
        }

        public async Task<List<CartItem>> GetByCartIdAsync(
            Guid cartId, bool tracking = false)
        {
            return await GetAll(tracking)
                .IgnoreQueryFilters()
                .Where(x => x.CartId == cartId && !x.IsDeleted)
                .ToListAsync();
        }

        public async Task<bool> IncreaseQuantityAsync(Guid cartItemId, int quantity)
        {
            var affectedRows = await GetAll()
                .Where(x =>
                    x.Id == cartItemId &&
                    x.Quantity + quantity <= x.Product.Stock)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        x => x.Quantity,
                        x => x.Quantity + quantity)
                    .SetProperty(
                        x => x.UpdatedAt, DateTime.UtcNow));

            return affectedRows > 0;
        }

        public async Task<bool> DecreaseQuantityAsync(Guid cartItemId, int quantity)
        {
            var affectedRows = await GetAll()
                .Where(x => x.Id == cartItemId &&
                quantity > 0 &&
                x.Quantity > quantity)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    x => x.Quantity,
                    x => x.Quantity - quantity)
                .SetProperty(
                    x => x.UpdatedAt, DateTime.UtcNow));

            return affectedRows > 0;
        }
    }
}
