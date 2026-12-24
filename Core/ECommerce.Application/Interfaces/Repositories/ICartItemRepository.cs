using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

public interface ICartItemRepository : IRepository<CartItem>
{

    Task<CartItem?> GetByCartAndProductAndPlanAsync(
        Guid cartId,
        Guid productId,
        Guid? subscriptionPlanId,
        bool tracking = false);


    Task<CartItem?> GetByIdAndCartIdAsync(
        Guid id,
        Guid cartId,
        bool tracking = false);

    Task<List<CartItem>> GetByCartIdAsync(
        Guid cartId,
        bool tracking = false);

    Task<bool> IncreaseQuantityAsync(
        Guid cartItemId,
        int quantity);

    Task<bool> DecreaseQuantityAsync(
        Guid cartItemId,
        int quantity);
}