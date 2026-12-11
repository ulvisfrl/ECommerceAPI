using ECommerce.Application.Common.Paginations;
using ECommerce.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task AssignRoleAsync(Guid id, string role);
        Task RemoveRoleAsync(Guid id, string role);
        Task<PagedResponse<UserResponseDto>> GetAllUsersAsync(Pagination pagination);
        Task<UserResponseDto> GetUserByIdAsync(Guid userId);
        Task<UserResponseDto> GetProfileAsync(Guid userId);
        Task<UserResponseDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto);
        Task DeactivateUserAsync(Guid userId);
        Task ActivateUserAsync(Guid userId);
        Task DeleteUserAsync(Guid userId);
    }
}
