using ECommerce.Application.Converters;
using ECommerce.Application.DTOs.Carts;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly ICartItemRepository _cartItemRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CartService(
        ICartRepository cartRepository,
        ICartItemRepository cartItemRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CartResponseDto> GetCartAsync(
        Guid? userId,
        Guid? guestToken)
    {
        ValidateOwner(userId, guestToken);

        var cart = await _cartRepository
            .GetCartWithItemsByOwnerAsync(userId, guestToken);

        if (cart is null)
        {
            return new CartResponseDto
            {
                UserId = userId
            };
        }

        return CartConverter.ToDto(cart);
    }


    public async Task AddItemAsync(
        Guid? userId,
        Guid? guestToken,
        AddCartItemDto dto)
    {
        ValidateOwner(userId, guestToken);

        if (dto.Quantity <= 0)
            throw new BadRequestException(
                "Quantity must be greater than zero.");

        var product = await GetProductOrThrowAsync(dto.ProductId);

        if (dto.Quantity > product.Stock)
            throw new BadRequestException("Insufficient stock.");

        decimal unitPrice;

        if (dto.SubscriptionPlanId.HasValue)
        {
            var plan = product.SubscriptionPlans.FirstOrDefault(x =>
                x.Id == dto.SubscriptionPlanId.Value);

            if (plan is null)
                throw new BadRequestException(
                    "Subscription plan does not belong to this product.");

            unitPrice = plan.DiscountPrice ?? plan.Price;
        }
        else
        {
            if (product.SubscriptionPlans.Any())
                throw new BadRequestException(
                    "Subscription plan is required.");

            unitPrice = product.DiscountPrice ?? product.Price;
        }

        var cart = await _cartRepository
            .GetByOwnerAsync(userId, guestToken, true);

        if (cart is null)
        {
            cart = CartConverter.ToEntity(userId, guestToken);
            await _cartRepository.AddAsync(cart);
        }

        var cartItem = await _cartItemRepository
            .GetByCartAndProductAndPlanAsync(
                cart.Id,
                dto.ProductId,
                dto.SubscriptionPlanId,
                true);

        if (cartItem is not null)
        {
            long newQuantity =
                (long)cartItem.Quantity + dto.Quantity;

            if (newQuantity > product.Stock)
                throw new BadRequestException("Insufficient stock.");

            var updated = await _cartItemRepository
                .IncreaseQuantityAsync(cartItem.Id, dto.Quantity);

            if (!updated)
                throw new BadRequestException(
                    "Unable to increase cart quantity.");
        }
        else
        {
            cartItem = CartItemConverter.ToEntity(dto, cart.Id);

            await _cartItemRepository.AddAsync(cartItem);
        }

        await _unitOfWork.SaveChangesAsync();
    }


    public async Task UpdateItemAsync(
        Guid? userId,
        Guid? guestToken,
        Guid itemId,
        UpdateCartItemDto dto)
    {
        ValidateOwner(userId, guestToken);

        if (dto.Quantity <= 0)
            throw new BadRequestException(
                "Quantity must be greater than zero.");

        var cart = await GetCartOrThrowAsync(userId, guestToken);

        var cartItem = await GetCartItemOrThrowAsync(itemId, cart.Id);

        var product = await GetProductOrThrowAsync(cartItem.ProductId);

        if (dto.Quantity > product.Stock)
            throw new BadRequestException("Insufficient stock.");

        CartItemConverter.Update(cartItem, dto);

        _cartItemRepository.Update(cartItem);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveItemAsync(
        Guid? userId,
        Guid? guestToken,
        Guid itemId)
    {
        ValidateOwner(userId, guestToken);

        var cart = await GetCartOrThrowAsync(userId, guestToken);

        var cartItem = await GetCartItemOrThrowAsync(itemId, cart.Id);

        _cartItemRepository.Delete(cartItem);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ClearCartAsync(
        Guid? userId,
        Guid? guestToken)
    {
        ValidateOwner(userId, guestToken);

        var cart = await _cartRepository
            .GetByOwnerAsync(userId, guestToken);

        if (cart is null)
            return;

        var cartItems = await _cartItemRepository
            .GetByCartIdAsync(cart.Id, true);

        foreach (var item in cartItems)
        {
            _cartItemRepository.Delete(item);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    private static void ValidateOwner(
        Guid? userId,
        Guid? guestToken)
    {
        if (userId.HasValue == guestToken.HasValue)
        {
            throw new BadRequestException(
                "Either UserId or GuestToken must be provided.");
        }
    }

    private async Task<Cart> GetCartOrThrowAsync(
        Guid? userId,
        Guid? guestToken)
    {
        var cart = await _cartRepository
            .GetByOwnerAsync(userId, guestToken);

        if (cart is null)
            throw new NotFoundException("Cart not found.");

        return cart;
    }

    private async Task<CartItem> GetCartItemOrThrowAsync(
        Guid itemId,
        Guid cartId)
    {
        var cartItem = await _cartItemRepository
            .GetByIdAndCartIdAsync(itemId, cartId, true);

        if (cartItem is null)
            throw new NotFoundException("Cart item not found.");

        return cartItem;
    }

    private async Task<Product> GetProductOrThrowAsync(Guid productId)
    {
        var product = await _productRepository
            .GetAll()
            .Include(x => x.SubscriptionPlans)
            .FirstOrDefaultAsync(x =>
                x.Id == productId && x.IsAvailable);

        if (product is null)
            throw new NotFoundException("Product not found.");

        return product;
    }

}