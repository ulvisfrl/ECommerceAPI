using ECommerce.Application.DTOs.Auth;
using ECommerce.Application.DTOs.Users;
using ECommerce.Persistence.Identity;


namespace ECommerce.Persistence.Converters
{
    public static class UserConverter
    {
        public static UserResponseDto ToDto(AppUser entity, IList<string> roles)
        {
            return new UserResponseDto
            {
                Id = entity.Id,
                FirstName = entity.FirsName,
                LastName = entity.LastName,
                UserName = entity.UserName!,
                Email = entity.Email!,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdateAt,
                Roles = roles.ToList()
            };
        }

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

        public static void Update(AppUser entity, UpdateProfileDto dto)
        {
            if (dto.FirstName is not null)
                entity.FirsName = dto.FirstName.Trim();

            if (dto.LastName is not null)
                entity.LastName = dto.LastName.Trim();

            if (dto.UserName is not null)
                entity.UserName = dto.UserName.Trim();

            entity.UpdateAt = DateTime.UtcNow;
        }
    }
}
