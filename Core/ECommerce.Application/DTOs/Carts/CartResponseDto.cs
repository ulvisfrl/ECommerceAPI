using System;
using System.Collections.Generic;

namespace ECommerce.Application.DTOs.Carts;

public class CartResponseDto
{
    public Guid Id { get; set; }

    public Guid? UserId { get; set; }

    public List<CartItemResponseDto> Items { get; set; } = new();

    public int TotalQuantity { get; set; }

    public decimal TotalPrice { get; set; }
}