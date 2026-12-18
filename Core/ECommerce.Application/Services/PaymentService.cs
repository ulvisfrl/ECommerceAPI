using ECommerce.Application.Converters;
using ECommerce.Application.DTOs.Payments;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services
{
    public class PaymentService : IPaymentService
    {
        readonly IPaymentRepository _paymentRepository;
        readonly IOrderRepository _orderRepository;
        readonly IUnitOfWork _unitOfWork;

        public PaymentService(IPaymentRepository paymentRepository, IUnitOfWork unitOfWork, IOrderRepository orderRepository)
        {
            _paymentRepository = paymentRepository;
            _unitOfWork = unitOfWork;
            _orderRepository = orderRepository;
        }


        public async Task<PaymentResponseDto> CreatePaymentAsync(Guid userId, CreatePaymentDto dto)
        {
            var order = await _orderRepository.GetOrderWithItemsAsync(dto.OrderId, userId);

            if (order is null)
                throw new NotFoundException("Order not found.");

            if (order.Status != OrderStatus.Pending)
                throw new BadRequestException("Payment can only be created for pending orders.");

            var existingPayment = await _paymentRepository.GetByOrderIdAsync(dto.OrderId);

            if (existingPayment is not null)
                throw new ConflictException("Payment already exists for this order.");

            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = order.TotalPrice,
                Status = PaymentStatus.Pending
            };

            await _paymentRepository.AddAsync(payment);
            await _unitOfWork.SaveChangesAsync();

            return PaymentConverter.ToDto(payment);
        }

        public async Task<PaymentResponseDto> SimulatePaymentAsync(Guid paymentId, bool isSuccessful)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var payment = await _paymentRepository
                    .GetByIdAsync(paymentId, tracking: true);

                if (payment is null)
                    throw new NotFoundException("Payment not found.");

                if (payment.Status != PaymentStatus.Pending)
                    throw new BadRequestException(
                        "Payment has already been processed.");

                payment.Status = isSuccessful
                    ? PaymentStatus.Completed
                    : PaymentStatus.Failed;

                if (isSuccessful)
                {
                    var order = await _orderRepository.GetByIdAsync(
                        payment.OrderId);

                    if (order is null)
                        throw new NotFoundException("Order not found.");

                    var updated = await _orderRepository.ChangeStatusAsync(
                        order.Id,
                        OrderStatus.Pending,
                        OrderStatus.Confirmed);

                    if (!updated)
                        throw new ConflictException(
                            "Order status has changed.");
                }

                _paymentRepository.Update(payment);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return PaymentConverter.ToDto(payment);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}

