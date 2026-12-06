using BoardGamePlanner.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BoardGamePlanner.Data.Seeding
{
    public class IdentitySeeder : IIdentitySeeder
    {
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<IdentityUser> userManager;
        private readonly IConfiguration configuration;

        public IdentitySeeder(
            RoleManager<IdentityRole> roleManager,
            UserManager<IdentityUser> userManager,
            IConfiguration configuration)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
            this.configuration = configuration;
        }

        public async Task SeedRolesAsync()
        {
            string[] roles =
            {
                RoleConstants.AdminRole,
                RoleConstants.UserRole
            };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    IdentityResult result = await roleManager
                        .CreateAsync(new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to create role: {role}");
                    }
                }
            }
        }

        public async Task SeedAdminUserAsync()
        {
            string? email = configuration["AdminUser:Email"];
            string? password = configuration["AdminUser:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Administrator credentials are missing.");
            }

            IdentityUser? adminUser = await userManager.FindByEmailAsync(email);

            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                IdentityResult result = await userManager
                    .CreateAsync(adminUser, password);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Failed to create administrator account.");
                }
            }

            if (!await userManager.IsInRoleAsync(adminUser, RoleConstants.AdminRole))
            {
                IdentityResult result = await userManager
                    .AddToRoleAsync(adminUser, RoleConstants.AdminRole);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Failed to assign Administrator role.");
                }
            }
        }
        public async Task SeedUserRolesAsync()
        {
            List<IdentityUser> users = await userManager.Users.ToListAsync();

            foreach (IdentityUser user in users)
            {
                IList<string> roles = await userManager.GetRolesAsync(user);

                if (roles.Count == 0)
                {
                    IdentityResult result = await userManager.AddToRoleAsync(
                        user, RoleConstants.UserRole);

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to assign User role to {user.Email}.");
                    }
                }
            }
        }
    }
}