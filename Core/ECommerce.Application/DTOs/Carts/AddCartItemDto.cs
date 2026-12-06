using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Carts
{
    public class AddCartItemDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
