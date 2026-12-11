using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Persistence.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> DecreaseStockAsync(Guid productId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity));

            var affectedRows = await GetAll()
                .Where(x => x.Id == productId &&
                            x.Stock >= quantity)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Stock, x => x.Stock - quantity)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));

            return affectedRows > 0;
        }

        public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null)
        {
            return await GetAll().AnyAsync(x => x.Name == name && (!excludeId.HasValue || x.Id != excludeId.Value));
        }

        public async Task<bool> IncreaseStockAsync(Guid productId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity));

            var affectedRows = await GetAll()
                .IgnoreQueryFilters()
                .Where(x => x.Id == productId)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Stock, x => x.Stock + quantity)
                .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));

            return affectedRows > 0;
        }
    }
}
