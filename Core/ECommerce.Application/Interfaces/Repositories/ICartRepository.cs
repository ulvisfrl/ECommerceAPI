using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

public interface ICartRepository : IRepository<Cart>
{
    Task<Cart?> GetByOwnerAsync(
        Guid? userId,
        Guid? guestToken,
        bool tracking = false);

    Task<Cart?> GetCartWithItemsByOwnerAsync(
        Guid? userId,
        Guid? guestToken,
        bool tracking = false);
}