
using ECommerce.Application.Common;
using ECommerce.Application.Common.Paginations;
using ECommerce.Application.DTOs.Users;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [Authorize(Roles = RoleConstants.Admin)]
        [HttpPost("{id:guid}/roles")]
        public async Task<IActionResult> AssignRole(
            Guid id,
            AssignRoleDto dto)
        {
            await _userService.AssignRoleAsync(id, dto.Role);
            return NoContent();
        }

        [Authorize(Roles = RoleConstants.Admin)]
        [HttpDelete("{id:guid}/roles/{role}")]
        public async Task<IActionResult> RemoveRole(
            Guid id,
            string role)
        {
            await _userService.RemoveRoleAsync(id, role);
            return NoContent();
        }

        [Authorize(Roles = RoleConstants.Admin)]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] Pagination pagination)
        {
            var users = await _userService.GetAllUsersAsync(pagination);
            return Ok(users);
        }

        [Authorize(Roles = RoleConstants.Admin)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            return Ok(user);
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var user = await _userService.GetProfileAsync(userId);
            return Ok(user);
        }

        [Authorize]
        [HttpPatch("profile")]
        public async Task<IActionResult> UpdateProfile(
            UpdateProfileDto dto)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var user = await _userService.UpdateProfileAsync(userId, dto);
            return Ok(user);
        }

        [Authorize(Roles = RoleConstants.Admin)]
        [HttpPatch("{id:guid}/activate")]
        public async Task<IActionResult> Activate(Guid id)
        {
            await _userService.ActivateUserAsync(id);
            return NoContent();
        }

        [Authorize(Roles = RoleConstants.Admin)]
        [HttpPatch("{id:guid}/deactivate")]
        public async Task<IActionResult> Deactivate(Guid id)
        {
            await _userService.DeactivateUserAsync(id);
            return NoContent();
        }

        [Authorize(Roles = RoleConstants.Admin)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _userService.DeleteUserAsync(id);
            return NoContent();
        }

        private bool TryGetUserId(out Guid userId)
        {
            return Guid.TryParse(
                User.FindFirstValue("sub"),
                out userId);
        }
    }
}
