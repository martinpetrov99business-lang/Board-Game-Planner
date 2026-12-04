using BoardGamePlanner.Common;
using BoardGamePlanner.Data;
using BoardGamePlanner.Services.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BoardGamePlanner.Services.Tests
{
    public class AdminUserServiceTests
    {
        private ServiceProvider CreateServiceProvider()
        {
            ServiceCollection services = new ServiceCollection();

            services.AddLogging();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

            services.AddIdentityCore<IdentityUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AdminUser:Email"] = "admin@boardgameplanner.com"
                })
                .Build();

            services.AddSingleton<IConfiguration>(configuration);

            services.AddScoped<AdminUserService>();

            return services.BuildServiceProvider();
        }

        // Creates the administrator and user roles required by the tests.
        private async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            IdentityResult adminResult = await roleManager.CreateAsync(
                new IdentityRole(RoleConstants.AdminRole));

            IdentityResult userResult = await roleManager.CreateAsync(
                new IdentityRole(RoleConstants.UserRole));

            Assert.True(adminResult.Succeeded);
            Assert.True(userResult.Succeeded);
        }

        // Creates a test user and assigns the specified roles.
        private async Task<IdentityUser> CreateUserAsync(
    UserManager<IdentityUser> userManager,
    string email,
    params string[] roles)
        {
            IdentityUser user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            IdentityResult createResult = await userManager.CreateAsync(user);

            Assert.True(createResult.Succeeded);

            foreach (string role in roles)
            {
                IdentityResult roleResult = await userManager.AddToRoleAsync(
                    user, role);

                Assert.True(roleResult.Succeeded);
            }

            return user;
        }

        // Tests whether promoting a user adds the administrator role while preserving the user role.
        [Fact]
        public async Task PromoteAsync_ShouldAddAdminRoleAndPreserveUserRole()
        {
            using ServiceProvider provider = CreateServiceProvider();
            using IServiceScope scope = provider.CreateScope();

            UserManager<IdentityUser> userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            RoleManager<IdentityRole> roleManager =
                scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            AdminUserService service =
                scope.ServiceProvider.GetRequiredService<AdminUserService>();

            await SeedRolesAsync(roleManager);

            IdentityUser user = await CreateUserAsync(
                userManager,
                "player@example.com",
                RoleConstants.UserRole);

            string? result = await service.PromoteAsync(user.Id);

            Assert.Null(result);

            Assert.True(await userManager.IsInRoleAsync(
                user, RoleConstants.AdminRole));

            Assert.True(await userManager.IsInRoleAsync(
                user, RoleConstants.UserRole));
        }

        // Tests whether demoting an administrator removes the administrator role while preserving the user role.
        [Fact]
        public async Task DemoteAsync_ShouldRemoveAdminRoleAndPreserveUserRole()
        {
            using ServiceProvider provider = CreateServiceProvider();
            using IServiceScope scope = provider.CreateScope();

            UserManager<IdentityUser> userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            RoleManager<IdentityRole> roleManager =
                scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            AdminUserService service =
                scope.ServiceProvider.GetRequiredService<AdminUserService>();

            await SeedRolesAsync(roleManager);

            IdentityUser admin = await CreateUserAsync(
                userManager,
                "admin@boardgameplanner.com",
                RoleConstants.AdminRole);

            IdentityUser user = await CreateUserAsync(
                userManager,
                "player@example.com",
                RoleConstants.UserRole,
                RoleConstants.AdminRole);

            string? result = await service.DemoteAsync(user.Id, admin.Id);

            Assert.Null(result);

            Assert.False(await userManager.IsInRoleAsync(
                user, RoleConstants.AdminRole));

            Assert.True(await userManager.IsInRoleAsync(
                user, RoleConstants.UserRole));

            Assert.True(await userManager.IsInRoleAsync(
                admin, RoleConstants.AdminRole));
        }

        // Tests whether an administrator is prevented from removing their own administrator rights.
        [Fact]
        public async Task DemoteAsync_ShouldRejectSelfDemotion()
        {
            using ServiceProvider provider = CreateServiceProvider();
            using IServiceScope scope = provider.CreateScope();

            UserManager<IdentityUser> userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            RoleManager<IdentityRole> roleManager =
                scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            AdminUserService service =
                scope.ServiceProvider.GetRequiredService<AdminUserService>();

            await SeedRolesAsync(roleManager);

            await CreateUserAsync(
                userManager,
                "admin@boardgameplanner.com",
                RoleConstants.AdminRole);

            IdentityUser admin = await CreateUserAsync(
                userManager,
                "player@example.com",
                RoleConstants.UserRole,
                RoleConstants.AdminRole);

            string? result = await service.DemoteAsync(admin.Id, admin.Id);

            Assert.Equal(
                "You cannot remove your own administrator rights.",
                result);

            Assert.True(await userManager.IsInRoleAsync(
                admin, RoleConstants.AdminRole));

            Assert.True(await userManager.IsInRoleAsync(
                admin, RoleConstants.UserRole));
        }

        // Tests whether demoting the seeded administrator is prevented.
        [Fact]
        public async Task DemoteAsync_ShouldRejectSeededAdministratorDemotion()
        {
            using ServiceProvider provider = CreateServiceProvider();
            using IServiceScope scope = provider.CreateScope();

            UserManager<IdentityUser> userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            RoleManager<IdentityRole> roleManager =
                scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            AdminUserService service =
                scope.ServiceProvider.GetRequiredService<AdminUserService>();

            await SeedRolesAsync(roleManager);

            IdentityUser seededAdmin = await CreateUserAsync(
                userManager,
                "admin@boardgameplanner.com",
                RoleConstants.AdminRole);

            IdentityUser otherAdmin = await CreateUserAsync(
                userManager,
                "player@example.com",
                RoleConstants.UserRole,
                RoleConstants.AdminRole);

            string? result = await service.DemoteAsync(
                seededAdmin.Id, otherAdmin.Id);

            Assert.Equal(
                "The seeded administrator cannot be demoted.",
                result);

            Assert.True(await userManager.IsInRoleAsync(
                seededAdmin, RoleConstants.AdminRole));

            Assert.True(await userManager.IsInRoleAsync(
                otherAdmin, RoleConstants.AdminRole));
        }

        // Tests whether demoting the last remaining administrator is prevented.
        [Fact]
        public async Task DemoteAsync_ShouldRejectLastAdministratorDemotion()
        {
            using ServiceProvider provider = CreateServiceProvider();
            using IServiceScope scope = provider.CreateScope();

            UserManager<IdentityUser> userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            RoleManager<IdentityRole> roleManager =
                scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            AdminUserService service =
                scope.ServiceProvider.GetRequiredService<AdminUserService>();

            await SeedRolesAsync(roleManager);

            IdentityUser admin = await CreateUserAsync(
                userManager,
                "player@example.com",
                RoleConstants.UserRole,
                RoleConstants.AdminRole);

            IdentityUser otherUser = await CreateUserAsync(
                userManager,
                "other@example.com",
                RoleConstants.UserRole);

            string? result = await service.DemoteAsync(
                admin.Id, otherUser.Id);

            Assert.Equal(
                "The last administrator cannot be demoted.",
                result);

            Assert.True(await userManager.IsInRoleAsync(
                admin, RoleConstants.AdminRole));

            IList<IdentityUser> administrators =
                await userManager.GetUsersInRoleAsync(RoleConstants.AdminRole);

            Assert.Single(administrators);
        }


    }
}