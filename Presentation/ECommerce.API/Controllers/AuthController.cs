using ECommerce.Application.DTOs.Auth;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            await _authService.RegisterAsync(dto);

            return StatusCode(StatusCodes.Status201Created, new
            {
                Message = "User registered successfully"
            });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _authService.LoginAsync(dto);

            return StatusCode(StatusCodes.Status200OK, new
            {
                Token = $"{user.AccessToken}"
            });
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userId = User.FindFirstValue("sub");

            if (!Guid.TryParse(userId, out var id))
                throw new UnauthorizedException("Invalid user.");

            await _authService.ChangePasswordAsync(id, dto);

            return StatusCode(StatusCodes.Status200OK, new
            {
                Message = "Password change successfuly"
            });
        }

        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            await _authService.ForgotPasswordAsync(dto);

            return StatusCode(StatusCodes.Status200OK, new
            {
                Message = "If the account exists, a reset link will be sent."
            });

        }

        [AllowAnonymous]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            await _authService.ResetPasswordAsync(dto);

            return StatusCode(StatusCodes.Status200OK, new
            {
                Message = "Password reset successfully."
            });
        }
    }
}
