using BoardGamePlanner.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BoardGamePlanner.Data.Seeding
{
    public class GameSeeder : IGameSeeder
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<IdentityUser> userManager;
        private readonly IConfiguration configuration;

        public GameSeeder(
            ApplicationDbContext dbContext,
            UserManager<IdentityUser> userManager,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
            this.configuration = configuration;
        }

        public async Task SeedGameCreatorsAsync()
        {
            string? email = configuration["AdminUser:Email"];

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new InvalidOperationException(
                    "Administrator email is missing.");
            }

            IdentityUser? adminUser = await userManager.FindByEmailAsync(email);

            if (adminUser == null)
            {
                throw new InvalidOperationException(
                    "Administrator account was not found.");
            }

            int[] seededGameIds = { 1, 2, 3, 4, 5, 6, 7 };

            List<Game> games = await dbContext.Games
                .Where(g => seededGameIds.Contains(g.Id) &&
                            g.CreatorId == null)
                .ToListAsync();

            if (games.Count == 0)
            {
                return;
            }

            foreach (Game game in games)
            {
                game.CreatorId = adminUser.Id;
            }

            await dbContext.SaveChangesAsync();
        }
    }
}