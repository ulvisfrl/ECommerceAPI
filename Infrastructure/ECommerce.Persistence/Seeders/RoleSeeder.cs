using ECommerce.Application.Common;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Persistence.Seeders
{
    public static class RoleSeeder
    {
        public static async Task SeedAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles =
            {
                RoleConstants.Admin,
                RoleConstants.User
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole<Guid>(role));

                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                        throw new InvalidOperationException(errors);
                    }
                }
            }

        }
    }
}
