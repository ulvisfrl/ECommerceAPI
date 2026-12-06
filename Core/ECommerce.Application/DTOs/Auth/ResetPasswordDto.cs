using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Auth
{
    public class ResetPasswordDto
    {
        public string Email { get; set; }
        public string Token { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
