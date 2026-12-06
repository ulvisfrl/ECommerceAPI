using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task AssignRoleAsync(Guid id, string role);
        Task RemoveRoleAsync(Guid id, string role);
    }
}
