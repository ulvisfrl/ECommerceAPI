using ECommerce.Application.Common.Paginations;
using ECommerce.Application.DTOs.Users;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Persistence.Converters;
using ECommerce.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Persistence.Services
{
    public class UserService : IUserService
    {
        readonly UserManager<AppUser> _userManager;
        readonly RoleManager<IdentityRole<Guid>> _roleManager;
        readonly IUserRepository _userRepository;

        public UserService(UserManager<AppUser> userManager, RoleManager<IdentityRole<Guid>> roleManager, IUserRepository userRepository)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _userRepository = userRepository;
        }

        public async Task AssignRoleAsync(Guid id, string role)
        {
            var user = await GetUserOrThrowAsync(id);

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

        public async Task ActivateUserAsync(Guid userId)
        {
            var user = await GetUserOrThrowAsync(userId);

            if (user.IsActive)
                throw new BadRequestException("User is already active.");

            user.IsActive = true;
            user.UpdateAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                throw new BadRequestException("Failed to activate user.");
        }

        public async Task DeactivateUserAsync(Guid userId)
        {
            var user = await GetUserOrThrowAsync(userId);

            if (!user.IsActive)
                throw new BadRequestException("User is already inactive.");

            user.IsActive = false;
            user.UpdateAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                throw new BadRequestException("Failed to deactivate user.");
        }

        public async Task DeleteUserAsync(Guid userId)
        {
            var user = await GetUserOrThrowAsync(userId);

            user.IsDeleted = true;
            user.IsActive = false;
            user.DeletedAt = DateTime.UtcNow;
            user.UpdateAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                throw new BadRequestException("Failed to delete user.");
        }

        public async Task<PagedResponse<UserResponseDto>> GetAllUsersAsync(Pagination pagination)
        {
            var query = _userManager.Users
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .ThenBy(x => x.Id);

            var totalCount = await query.CountAsync();

            var users = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            var userIds = users.Select(x => x.Id).ToList();

            var rolesDictionary = await _userRepository.GetUserRolesAsync(userIds);

            var result = users.Select(user =>
            {
                rolesDictionary.TryGetValue(user.Id, out var roles);

                return UserConverter.ToDto(user, roles!);
            }).ToList();


            return new PagedResponse<UserResponseDto>
            {
                Items = result,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<UserResponseDto> GetProfileAsync(Guid userId)
        {
            var user = await GetUserOrThrowAsync(userId);

            if (!user.IsActive)
                throw new UnauthorizedException("Account is inactive");

            var roles = await _userManager.GetRolesAsync(user);

            return UserConverter.ToDto(user, roles);
        }

        public async Task<UserResponseDto> GetUserByIdAsync(Guid userId)
        {
            var user = await GetUserOrThrowAsync(userId);

            var roles = await _userManager.GetRolesAsync(user);

            return UserConverter.ToDto(user, roles);
        }

        public async Task RemoveRoleAsync(Guid id, string role)
        {
            var user = await GetUserOrThrowAsync(id);

            if (!await _userManager.IsInRoleAsync(user, role))
                throw new BadRequestException("User does not have this role.");

            var result = await _userManager.RemoveFromRoleAsync(user, role);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                throw new BadRequestException(errors);
            }
        }

        public async Task<UserResponseDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto)
        {
            var user = await GetUserOrThrowAsync(userId);

            if (!user.IsActive)
                throw new UnauthorizedException("Account is inactive.");

            if (dto.UserName is not null)
            {
                var existingUser = await _userManager.FindByNameAsync(dto.UserName.Trim());

                if (existingUser is not null && existingUser.Id != userId)
                    throw new ConflictException("Username already exists.");
            }

            UserConverter.Update(user, dto);

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new BadRequestException(string.Join(", ", result.Errors.Select(x => x.Description)));
            }

            var roles = await _userManager.GetRolesAsync(user);

            return UserConverter.ToDto(user, roles);
        }

        private async Task<AppUser> GetUserOrThrowAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user is null || user.IsDeleted)
                throw new NotFoundException("User not found.");

            return user;
        }
    }
}
