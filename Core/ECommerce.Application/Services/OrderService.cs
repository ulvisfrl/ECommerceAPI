using ECommerce.Application.Common.Paginations;
using ECommerce.Application.Converters;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services
{
    public class OrderService : IOrderService
    {
        readonly IOrderRepository _orderRepository;
        readonly IUnitOfWork _unitOfWork;
        readonly ICartItemRepository _cartItemRepository;
        readonly ICartRepository _cartRepository;
        readonly IProductRepository _productRepository;

        public OrderService(IOrderRepository orderRepository, IUnitOfWork unitOfWork, ICartItemRepository cartItemRepository, ICartRepository cartRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _cartItemRepository = cartItemRepository;
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public async Task CancelOrderAsync(Guid userId, Guid orderId)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var order = await GetOrderOrThrowAsync(userId, orderId);

                if (order.Status != OrderStatus.Pending &&
                    order.Status != OrderStatus.Confirmed)
                {
                    throw new BadRequestException(
                        "This order cannot be cancelled.");
                }

                var updated = await _orderRepository.ChangeStatusAsync(
                    order.Id,
                    order.Status,
                    OrderStatus.Cancelled);

                if (!updated)
                    throw new ConflictException("Order status has changed.");

                foreach (var item in order.OrderItems
                             .OrderBy(x => x.ProductId))
                {
                    var restored = await _productRepository
                        .IncreaseStockAsync(item.ProductId, item.Quantity);

                    if (!restored)
                        throw new ConflictException(
                            "Failed to restore product stock.");
                }

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<OrderResponseDto> CreateOrderAsync(Guid userId, CreateOrderDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var cart = await _cartRepository.GetCartWithItemsAsync(userId);

                if (cart is null || !cart.CartItems.Any())
                    throw new BadRequestException("Cart is empty.");

                var order = OrderConverter.ToEntity(dto, userId, cart);

                foreach (var item in order.OrderItems.OrderBy(x => x.ProductId))
                {
                    var updated = await _productRepository.DecreaseStockAsync(item.ProductId, item.Quantity);

                    if (!updated)
                        throw new BadRequestException($"Insufficient stock for {item.ProductName}.");
                }

                await _orderRepository.AddAsync(order);

                await ClearCartAsync(cart.Id);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                return OrderConverter.ToDto(order);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }


        public async Task<List<OrderResponseDto>> GetMyOrderAsync(Guid userId)
        {
            var orders = await _orderRepository
                .GetAll()
                .Where(x => x.UserId == userId)
                .Include(x => x.OrderItems)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return orders.Select(OrderConverter.ToDto).ToList();
        }

        public async Task<OrderResponseDto> GetOrderByAsync(Guid userId, Guid orderId)
        {
            var order = await GetOrderOrThrowAsync(userId, orderId);

            return OrderConverter.ToDto(order);
        }

        public async Task UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusDto dto)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);

            if (order is null)
                throw new NotFoundException("Order not found.");

            if (!IsValidStatusTransition(order.Status, dto.Status))
                throw new BadRequestException("Invalid order status transition.");

            var updated = await _orderRepository.ChangeStatusAsync(
                order.Id,
                order.Status,
                dto.Status);

            if (!updated)
                throw new ConflictException("Order status has changed.");
        }


        private async Task<Order> GetOrderOrThrowAsync(Guid userId, Guid orderId, bool tracking = false)
        {
            var order = await _orderRepository
                .GetOrderWithItemsAsync(orderId, userId, tracking);

            if (order is null)
                throw new NotFoundException("Order not found.");

            return order;
        }

        private async Task ClearCartAsync(Guid cartId)
        {
            var cartItems = await _cartItemRepository
                .GetByCartIdAsync(cartId, tracking: true);

            foreach (var item in cartItems)
            {
                _cartItemRepository.Delete(item);
            }
        }

        private static bool IsValidStatusTransition(OrderStatus currentStatus, OrderStatus newStatus)
        {
            return (currentStatus, newStatus) switch
            {
                (OrderStatus.Pending, OrderStatus.Confirmed) => true,

                (OrderStatus.Confirmed, OrderStatus.Shipped) => true,

                (OrderStatus.Shipped, OrderStatus.Delivered) => true,

                _ => false
            };
        }

        public async Task<PagedResponse<OrderResponseDto>> GetAllOrdersAsync(Pagination pagination)
        {
            var query = _orderRepository.GetAll()
                .Include(x => x.OrderItems)
                .OrderByDescending(x => x.CreatedAt)
                .ThenBy(x => x.Id);

            var totalCount = await query.CountAsync();

            var orders = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResponse<OrderResponseDto>
            {
                Items = orders.Select(OrderConverter.ToDto).ToList(),
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
