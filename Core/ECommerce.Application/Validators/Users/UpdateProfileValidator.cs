using ECommerce.Application.DTOs.Users;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Validators.Users
{
    public class UpdateProfileValidator : AbstractValidator<UpdateProfileDto>
    {
        public UpdateProfileValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(50)
                .When(x => x.FirstName is not null);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(50)
                .When(x => x.LastName is not null);

            RuleFor(x => x.UserName)
                .NotEmpty()
                .MaximumLength(256)
                .When(x => x.UserName is not null);

            RuleFor(x => x)
                .Must(x => x.FirstName is not null ||
                x.LastName is not null ||
                x.UserName is not null)
                .WithMessage("At least one field must be provided.");
        }
    }
}
