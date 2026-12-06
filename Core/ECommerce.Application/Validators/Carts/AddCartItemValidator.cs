using ECommerce.Application.DTOs.Carts;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Validators.Carts
{
    public class AddCartItemValidator : AbstractValidator<AddCartItemDto>
    {
        public AddCartItemValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product id is required.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage(
                    "Quantity must be greater than zero.");
        }
    }
}
