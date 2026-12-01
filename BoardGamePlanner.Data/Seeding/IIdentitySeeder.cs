namespace BoardGamePlanner.Data.Seeding
{
    public interface IIdentitySeeder
    {
        Task SeedRolesAsync();

        Task SeedAdminUserAsync();

        Task SeedUserRolesAsync();
    }
}