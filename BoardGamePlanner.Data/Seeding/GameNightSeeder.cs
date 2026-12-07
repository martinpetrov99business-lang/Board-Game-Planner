using BoardGamePlanner.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BoardGamePlanner.Data.Seeding
{
    public class GameNightSeeder : IGameNightSeeder
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<IdentityUser> userManager;
        private readonly IConfiguration configuration;

        public GameNightSeeder(
            ApplicationDbContext dbContext,
            UserManager<IdentityUser> userManager,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
            this.configuration = configuration;
        }

        public async Task SeedGameNightsAsync()
        {
            if (await dbContext.GameNights.AnyAsync())
            {
                return;
            }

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
            DateTime today = DateTime.Today;

            List<GameNight> gameNights = new List<GameNight>
{
    new GameNight
    {
        Title = "Catan Tournament",
        Date = today.AddDays(2).AddHours(18),
        MaxGuests = 12,
        Notes = "Join us for an evening of trading and building settlements.",
        VenueId = 1,
        CreatorId = adminUser.Id
    },
    new GameNight
    {
        Title = "Chess Championship",
        Date = today.AddDays(4).AddHours(17),
        MaxGuests = 8,
        Notes = "A friendly chess tournament for players of all skill levels.",
        VenueId = 2,
        CreatorId = adminUser.Id
    },
    new GameNight
    {
        Title = "Ticket to Ride Evening",
        Date = today.AddDays(6).AddHours(19),
        MaxGuests = 10,
        Notes = "Build railway routes and compete with fellow board game enthusiasts.",
        VenueId = 3,
        CreatorId = adminUser.Id
    },
    new GameNight
    {
        Title = "Pandemic Cooperative Night",
        Date = today.AddDays(8).AddHours(18),
        MaxGuests = 8,
        Notes = "Work together to save the world from dangerous diseases.",
        VenueId = 4,
        CreatorId = adminUser.Id
    },
    new GameNight
    {
        Title = "Terraforming Mars Night",
        Date = today.AddDays(10).AddHours(17),
        MaxGuests = 10,
        Notes = "Develop projects and compete to make Mars habitable.",
        VenueId = 2,
        CreatorId = adminUser.Id
    },
    new GameNight
    {
        Title = "Gloomhaven Adventure",
        Date = today.AddDays(-3).AddHours(18),
        MaxGuests = 4,
        Notes = "Explore a fantasy world through tactical cooperative adventures.",
        VenueId = 3,
        CreatorId = adminUser.Id
    },
    new GameNight
    {
        Title = "Carcassonne Weekend",
        Date = today.AddDays(-7).AddHours(16),
        MaxGuests = 10,
        Notes = "Build medieval landscapes and compete for the highest score.",
        VenueId = 1,
        CreatorId = adminUser.Id
    }
};

            int[] gameIds = { 1, 6, 2, 4, 5, 7, 3 };

            for (int i = 0; i < gameNights.Count; i++)
            {
                gameNights[i].GameNightGames.Add(new GameNightGame
                {
                    GameId = gameIds[i]
                });
            }

            await dbContext.GameNights.AddRangeAsync(gameNights);
            await dbContext.SaveChangesAsync();
        }
    }
}