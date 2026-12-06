using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Users;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [Authorize(Roles = RoleConstants.Admin)]
        [HttpPost("{id:guid}/roles")]
        public async Task<IActionResult> AssignRole(Guid id, AssignRoleDto dto)
        {
            await _userService.AssignRoleAsync(id, dto.Role);
            return NoContent();
        }

        [Authorize(Roles = RoleConstants.Admin)]
        [HttpPost("{id:guid}/roles/{role}")]
        public async Task<IActionResult> RemoveRole(Guid id, string role)
        {
            await _userService.RemoveRoleAsync(id,role);
            return NoContent();
        }
    }
}
