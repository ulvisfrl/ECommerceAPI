using ECommerce.Application.Converters;
using ECommerce.Application.DTOs.Carts;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services
{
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

        public async Task<CartResponseDto> GetCartAsync(Guid userId)
        {
            var cart = await _cartRepository
                .GetCartWithItemsAsync(userId);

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
            Guid userId, AddCartItemDto dto)
        {
            if (dto.Quantity <= 0)
                throw new BadRequestException(
                    "Quantity must be greater than zero.");

            var product = await GetProductOrThrowAsync(
                dto.ProductId);

            if (dto.Quantity > product.Stock)
                throw new BadRequestException(
                    "Insufficient stock.");

            var cart = await _cartRepository
                .GetByUserIdAsync(userId, true);

            if (cart is null)
            {
                cart = CartConverter.ToEntity(userId);

                await _cartRepository.AddAsync(cart);
            }

            var cartItem = await _cartItemRepository
                .GetByCartAndProductIdAsync(
                    cart.Id, dto.ProductId, true);

            if (cartItem is not null)
            {
                if (dto.Quantity > product.Stock - cartItem.Quantity)
                    throw new BadRequestException(
                        "Insufficient stock.");

                cartItem.Quantity += dto.Quantity;

                _cartItemRepository.Update(cartItem);
            }
            else
            {
                cartItem = CartItemConverter.ToEntity(
                    dto, cart.Id);

                await _cartItemRepository.AddAsync(cartItem);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateItemAsync(
            Guid userId, Guid itemId, UpdateCartItemDto dto)
        {
            if (dto.Quantity <= 0)
                throw new BadRequestException(
                    "Quantity must be greater than zero.");

            var cart = await GetCartOrThrowAsync(userId);

            var cartItem = await GetCartItemOrThrowAsync(
                itemId, cart.Id);

            var product = await GetProductOrThrowAsync(
                cartItem.ProductId);

            if (dto.Quantity > product.Stock)
                throw new BadRequestException(
                    "Insufficient stock.");

            CartItemConverter.Update(cartItem, dto);

            _cartItemRepository.Update(cartItem);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoveItemAsync(
            Guid userId, Guid itemId)
        {
            var cart = await GetCartOrThrowAsync(userId);

            var cartItem = await GetCartItemOrThrowAsync(
                itemId, cart.Id);

            _cartItemRepository.Delete(cartItem);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ClearCartAsync(Guid userId)
        {
            var cart = await _cartRepository
                .GetByUserIdAsync(userId);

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

        private async Task<Cart> GetCartOrThrowAsync(
            Guid userId)
        {
            var cart = await _cartRepository
                .GetByUserIdAsync(userId);

            if (cart is null)
                throw new NotFoundException("Cart not found.");

            return cart;
        }

        private async Task<CartItem> GetCartItemOrThrowAsync(
            Guid itemId, Guid cartId)
        {
            var cartItem = await _cartItemRepository
                .GetByIdAndCartIdAsync(itemId, cartId, true);

            if (cartItem is null)
                throw new NotFoundException(
                    "Cart item not found.");

            return cartItem;
        }

        private async Task<Product> GetProductOrThrowAsync(
            Guid productId)
        {
            var product = await _productRepository
                .GetByIdAsync(productId);

            if (product is null)
                throw new NotFoundException(
                    "Product not found.");

            return product;
        }
    }
}