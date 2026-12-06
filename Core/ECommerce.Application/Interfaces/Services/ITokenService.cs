using ECommerce.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Repositories
{
    public interface ITokenService
    {
        TokenResponseDto GenerateToken(Guid id, string email, IEnumerable<string> roles);
    }
}
