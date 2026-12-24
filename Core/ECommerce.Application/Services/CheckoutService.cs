using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;

namespace ECommerce.Application.Services;

public class CheckoutService : ICheckoutService
{
    private readonly IProductRepository _productRepository;
    private readonly ICartRepository _cartRepository;

    public CheckoutService(
        IProductRepository productRepository,
        ICartRepository cartRepository)
    {
        _productRepository = productRepository;
        _cartRepository = cartRepository;
    }

    public async Task<CheckoutResponseDto> GetProductCheckoutAsync(
        Guid productId)
    {
        var product = await _productRepository.GetByIdAsync(productId);

        if (product is null)
            throw new NotFoundException("Product not found.");

        if (!product.IsAvailable)
            throw new BadRequestException("Product is not available.");

        if (product.Stock <= 0)
            throw new BadRequestException("Product is out of stock.");

        return new CheckoutResponseDto
        {
            Message = $"Salam! {product.Name} məhsulunu sifariş etmək istəyirəm.",
            Items = new List<CheckoutItemDto>
            {
                new()
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = 1,
                    UnitPrice = product.Price,
                    TotalPrice = product.Price
                }
            },
            TotalPrice = product.Price
        };
    }

    public async Task<CheckoutResponseDto> GetCartCheckoutAsync(
        Guid? userId,
        Guid? guestToken)
    {
        var cart = await _cartRepository.GetCartWithItemsByOwnerAsync(
            userId,
            guestToken);

        if (cart is null || !cart.CartItems.Any())
            throw new BadRequestException("Your cart is empty.");

        var items = new List<CheckoutItemDto>();

        foreach (var cartItem in cart.CartItems)
        {
            var product = cartItem.Product;

            if (!product.IsAvailable)
                throw new BadRequestException(
                    $"{product.Name} is not available.");

            if (product.Stock < cartItem.Quantity)
                throw new BadRequestException(
                    $"Insufficient stock for {product.Name}.");

            items.Add(new CheckoutItemDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = cartItem.Quantity,
                UnitPrice = product.Price,
                TotalPrice = product.Price * cartItem.Quantity
            });
        }

        var totalPrice = items.Sum(x => x.TotalPrice);

        var message = "Salam! Sifariş vermək istəyirəm:\n\n" +
                      string.Join("\n",
                          items.Select((item, index) =>
                              $"{index + 1}. {item.ProductName} - " +
                              $"{item.Quantity} x {item.UnitPrice} AZN = " +
                              $"{item.TotalPrice} AZN")) +
                      $"\n\nÜmumi məbləğ: {totalPrice} AZN";

        return new CheckoutResponseDto
        {
            Message = message,
            Items = items,
            TotalPrice = totalPrice
        };
    }
}
