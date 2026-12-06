using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Carts
{
    public class CartResponseDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalPrice { get; set; }
        public ICollection<CartItemResponseDto> Items { get; set; } = new List<CartItemResponseDto>();
    }
}
