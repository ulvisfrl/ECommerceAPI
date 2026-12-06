using ECommerce.Application.DTOs.Carts;
using FluentValidation;

namespace ECommerce.Application.Validators.Carts
{
    public class UpdateCartItemValidator
        : AbstractValidator<UpdateCartItemDto>
    {
        public UpdateCartItemValidator()
        {
            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage(
                    "Quantity must be greater than zero.");
        }
    }
}