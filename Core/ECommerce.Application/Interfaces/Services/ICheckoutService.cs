namespace ECommerce.Application.Interfaces.Services;

public interface ICheckoutService
{
    Task<CheckoutResponseDto> GetProductCheckoutAsync(Guid productId);

    Task<CheckoutResponseDto> GetCartCheckoutAsync(
        Guid? userId,
        Guid? guestToken);
}