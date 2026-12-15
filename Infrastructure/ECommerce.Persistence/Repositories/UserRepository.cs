using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Dictionary<Guid, List<string>>> GetUserRolesAsync(List<Guid> userIds)
        {
            var userRoles = await (
                from userRole in _context.UserRoles
                join role in _context.Roles
                on userRole.RoleId equals role.Id
                where userIds.Contains(userRole.RoleId)
                select new
                {
                    userRole.UserId,
                    RoleName = role.Name
                }).ToListAsync();

            return userRoles
                .GroupBy(x => x.UserId)
                .ToDictionary(
                       x => x.Key,
                       x => x.Select(x => x.RoleName).ToList()
                );
        }
    }
}
