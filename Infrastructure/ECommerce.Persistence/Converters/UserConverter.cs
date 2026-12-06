using ECommerce.Application.DTOs.Auth;
using ECommerce.Persistence.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Persistence.Converters
{
    public static class UserConverter
    {
        public static AppUser ToEntity(RegisterDto dto)
        {
            return new AppUser
            {
                FirsName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                UserName = dto.UserName.Trim(),
                Email = dto.Email.Trim()
            };
        }
    }
}
