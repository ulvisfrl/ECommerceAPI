using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Persistence.Services
{
    public class UserService : IUserService
    {
        readonly UserManager<AppUser> _userManager;
        readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public UserService(UserManager<AppUser> userManager, RoleManager<IdentityRole<Guid>> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }


        public async Task AssignRoleAsync(Guid id, string role)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user is null || user.IsDeleted)
                throw new NotFoundException("User not found.");

            if (!await _roleManager.RoleExistsAsync(role))
                throw new NotFoundException("Role not found.");

            if (await _userManager.IsInRoleAsync(user, role))
                throw new ConflictException("User already has this role.");

            var result = await _userManager.AddToRoleAsync(user, role);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                throw new BadRequestException(errors);
            }
        }

        public async Task RemoveRoleAsync(Guid id, string role)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user is null || user.IsDeleted)
                throw new NotFoundException("User not found.");

            if (!await _userManager.IsInRoleAsync(user, role))
                throw new BadRequestException("User does not have this role.");

            var result = await _userManager.RemoveFromRoleAsync(user, role);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                throw new BadRequestException(errors);
            }
        }
    }
}
