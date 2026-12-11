using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Auth;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Persistence.Converters;
using ECommerce.Persistence.Identity;
using ECommerce.Persistence.Settings;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ECommerce.Persistence.Services
{
    public class AuthService : IAuthService
    {
        readonly UserManager<AppUser> _userManager;
        readonly SignInManager<AppUser> _signInManager;
        readonly ITokenService _tokenService;
        readonly ApiSettings _apiSettings;
        readonly IEmailService _emailService;
        readonly IUnitOfWork _unitOfWork;


        public AuthService(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            ITokenService tokenService,
            IOptions<ApiSettings> apiSettings,
            IEmailService emailService,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _apiSettings = apiSettings.Value;
            _emailService = emailService;
            _unitOfWork = unitOfWork;
        }

        public async Task ChangePasswordAsync(Guid id, ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user is null || user.IsDeleted || !user.IsActive)
                throw new NotFoundException("User not found.");

            if (!user.IsActive)
                throw new BadRequestException("User is not active.");

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                throw new BadRequestException(errors);
            }
        }



        public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user is null || !user.IsActive || user.IsDeleted)
            {
                throw new UnauthorizedException("Invalid email or password.");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);

            if (!result.Succeeded)
                throw new UnauthorizedException("Invalid email or username.");

            var roles = await _userManager.GetRolesAsync(user);

            return _tokenService.GenerateToken(user.Id, user.Email!, roles);
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var user = UserConverter.ToEntity(dto);

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var result = await _userManager.CreateAsync(user, dto.Password);

                if (!result.Succeeded)
                {
                    if (result.Errors.Any(x => x.Code == "DuplicateEmail" || x.Code == "DuplicateUserName"))
                    {
                        throw new ConflictException("Email or username already exists");
                    }

                    var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                    throw new BadRequestException(errors);
                }

                var roleResult = await _userManager.AddToRoleAsync(user, RoleConstants.User);

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException("Failed to assing user role.");

                }

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }


        }

        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user is null || !user.IsActive || user.IsDeleted)
                return;

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var baseUrl = _apiSettings.BaseUrl;

            var resetLink = QueryHelpers.AddQueryString(
                $"{baseUrl.TrimEnd('/')}/reset-password",
                new Dictionary<string, string?>
                {
                    ["email"] = user.Email,
                    ["token"] = encodedToken
                });

            var safeLink = WebUtility.HtmlEncode(resetLink);

            var body = $"""
                <h>Reset Your Password</h2>

                <p>Click the link below to reset your password.</p>

                <a href="{safeLink}">Reset Password</a>

                <p>This link expires in 15 minutes.</p>
                <p>If you did not request this, please ignore this email.</p>
                """;

            await _emailService.SendEmail(user.Email!, "Password Reset", body);

        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user is null || !user.IsActive || user.IsDeleted)
                throw new UnauthorizedException("invalid user.");

            string decodedToken;

            try
            {
                decodedToken = Encoding.UTF8.GetString(
                    WebEncoders.Base64UrlDecode(dto.Token));
            }
            catch (FormatException)
            {
                throw new BadRequestException(
                    "Invalid password reset token.");
            }

            var result = await _userManager.ResetPasswordAsync(user, decodedToken, dto.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(x => x.Description));

                throw new BadRequestException(errors);
            }
        }

       
    }
}
