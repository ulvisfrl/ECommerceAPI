using ECommerce.Application.DTOs.Payments;
using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Converters
{
    public static class PaymentConverter
    {
        public static PaymentResponseDto ToDto(Payment entity)
        {
            return new PaymentResponseDto
            {
                Id = entity.Id,
                Amount = entity.Amount,
                OrderId = entity.OrderId,
                Status = entity.Status,
                CreatedAt = entity.CreatedAt
            };
        }
    }
}
