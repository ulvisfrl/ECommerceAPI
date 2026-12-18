using ECommerce.Application.DTOs.Payments;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> CreatePaymentAsync(Guid userId, CreatePaymentDto dto);
        Task<PaymentResponseDto> SimulatePaymentAsync(Guid paymentId, bool isSuccessful);
    }
}
