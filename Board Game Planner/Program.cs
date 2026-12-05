

namespace Board_Game_Planner
{
    using BoardGamePlanner.Data;
    using BoardGamePlanner.Data.Seeding;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using BoardGamePlanner.Services.Core;
    using BoardGamePlanner.Services.Core.Contracts;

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
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IGameNightService, GameNightService>();
            builder.Services.AddScoped<IGameService, GameService>();
            builder.Services.AddScoped<IVenueService, VenueService>();
            builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();
            builder.Services.AddScoped<IAdminGameService, AdminGameService>();
            builder.Services.AddScoped<IAdminGameNightService, AdminGameNightService>();
            builder.Services.AddScoped<IAdminUserService, AdminUserService>();
            builder.Services.AddScoped<IIdentitySeeder, IdentitySeeder>();
            builder.Services.AddScoped<IReviewService, ReviewService>();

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
            }

            
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
