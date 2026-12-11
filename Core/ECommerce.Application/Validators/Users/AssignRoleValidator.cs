using ECommerce.Application.DTOs.Users;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Validators.Users
{
    public class AssignRoleValidator : AbstractValidator<AssignRoleDto>
    {
        public AssignRoleValidator()
        {
            RuleFor(x => x.Role)
                .NotEmpty()
                .WithMessage("Role is required.")
                .MaximumLength(256)
                .WithMessage("Role cannot exceed 256 characters.");
        }
    }
}
