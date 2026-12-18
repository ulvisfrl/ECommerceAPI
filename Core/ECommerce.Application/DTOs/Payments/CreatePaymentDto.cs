using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Payments
{
    public class CreatePaymentDto
    {
        public Guid OrderId { get; set; }
    }
}
