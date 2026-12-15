using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<Dictionary<Guid, List<string>>> GetUserRolesAsync(List<Guid> userIds);
    }
}
