using BoardGamePlanner.Common;
using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BoardGamePlanner.Services.Core
{
    public class AdminUserService : IAdminUserService
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly IConfiguration configuration;

        public AdminUserService(
            UserManager<IdentityUser> userManager,
            IConfiguration configuration)
        {
            this.userManager = userManager;
            this.configuration = configuration;
        }

        public async Task<IEnumerable<AdminUserViewModel>> GetAllAsync()
        {
            List<IdentityUser> users = await userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            List<AdminUserViewModel> result = new List<AdminUserViewModel>();

            foreach (IdentityUser user in users)
            {
                IList<string> roles = await userManager.GetRolesAsync(user);

                result.Add(new AdminUserViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? "Unknown",
                    Roles = roles,
                    IsAdmin = roles.Contains(RoleConstants.AdminRole)
                });
            }

            return result;
        }

        public async Task<string?> PromoteAsync(string userId)
        {
            IdentityUser? user = await userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return "User not found.";
            }

            if (await userManager.IsInRoleAsync(user, RoleConstants.AdminRole))
            {
                return "This user is already an administrator.";
            }

            IdentityResult result = await userManager.AddToRoleAsync(
                user, RoleConstants.AdminRole);

            if (!result.Succeeded)
            {
                return string.Join(" ", result.Errors.Select(e => e.Description));
            }

            return null;
        }

        public async Task<string?> DemoteAsync(string userId, string currentUserId)
        {
            IdentityUser? user = await userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return "User not found.";
            }

            if (userId == currentUserId)
            {
                return "You cannot remove your own administrator rights.";
            }

            if (!await userManager.IsInRoleAsync(user, RoleConstants.AdminRole))
            {
                return "This user is not an administrator.";
            }

            string? seededAdminEmail = configuration["AdminUser:Email"];

            if (string.Equals(user.Email, seededAdminEmail,
                StringComparison.OrdinalIgnoreCase))
            {
                return "The seeded administrator cannot be demoted.";
            }

            IList<IdentityUser> administrators =
                await userManager.GetUsersInRoleAsync(RoleConstants.AdminRole);

            if (administrators.Count <= 1)
            {
                return "The last administrator cannot be demoted.";
            }

            IdentityResult result = await userManager.RemoveFromRoleAsync(
                user, RoleConstants.AdminRole);

            if (!result.Succeeded)
            {
                return string.Join(" ", result.Errors.Select(e => e.Description));
            }

            return null;
        }
    }
}