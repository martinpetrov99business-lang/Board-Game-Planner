

namespace Board_Game_Planner
{
    using BoardGamePlanner.Data;
    using BoardGamePlanner.Data.Seeding;
    using BoardGamePlanner.Services.Core;
    using BoardGamePlanner.Services.Core.Contracts;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);


            string connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews(options => { options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()); });
            builder.Services.AddScoped<IGameNightService, GameNightService>();
            builder.Services.AddScoped<IGameService, GameService>();
            builder.Services.AddScoped<IVenueService, VenueService>();
            builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();
            builder.Services.AddScoped<IAdminGameService, AdminGameService>();
            builder.Services.AddScoped<IAdminGameNightService, AdminGameNightService>();
            builder.Services.AddScoped<IAdminUserService, AdminUserService>();
            builder.Services.AddScoped<IIdentitySeeder, IdentitySeeder>();
            builder.Services.AddScoped<IGameSeeder, GameSeeder>();
            builder.Services.AddScoped<IGameNightSeeder, GameNightSeeder>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<IProfileService, ProfileService>();

            WebApplication app = builder.Build();

            using (IServiceScope scope = app.Services.CreateScope())
            {
                ApplicationDbContext db = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                await db.Database.MigrateAsync();

                IIdentitySeeder identitySeeder = scope.ServiceProvider
                    .GetRequiredService<IIdentitySeeder>();

                await identitySeeder.SeedRolesAsync();
                await identitySeeder.SeedAdminUserAsync();
                await identitySeeder.SeedUserRolesAsync();
                IGameSeeder gameSeeder = scope.ServiceProvider.GetRequiredService<IGameSeeder>();

                await gameSeeder.SeedGameCreatorsAsync();

                IGameNightSeeder gameNightSeeder = scope.ServiceProvider.GetRequiredService<IGameNightSeeder>();

                await gameNightSeeder.SeedGameNightsAsync();
            }


            app.UseExceptionHandler("/Home/Error");

            app.UseStatusCodePagesWithReExecute("/Home/HandleStatusCode", "?code={0}");

            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            await app.RunAsync();
        }
    }
}
