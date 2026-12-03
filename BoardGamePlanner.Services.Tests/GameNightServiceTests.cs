using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core;
using BoardGamePlanner.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BoardGamePlanner.Services.Tests
{
    public class GameNightServiceTests
    {
        private ApplicationDbContext CreateDbContext()
        {
            DbContextOptions<ApplicationDbContext> options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteGameNightAndAssociatedRecords()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameNightService service = new GameNightService(dbContext);

            IdentityUser creator = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "creator"
            };

            IdentityUser guest = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "guest"
            };

            Venue venue = new Venue
            {
                Name = "Test Venue",
                Address = "15 Test Street",
                Capacity = 20
            };

            Game game = new Game
            {
                Title = "Test Board Game",
                Description = "A game used for unit testing.",
                MinPlayers = 2,
                MaxPlayers = 4,
                PlayTimeMinutes = 60,
                Complexity = Complexity.Medium
            };

            await dbContext.Users.AddRangeAsync(creator, guest);
            await dbContext.Venues.AddAsync(venue);
            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();

            GameNight gameNight = new GameNight
            {
                Title = "Test Game Night",
                Date = DateTime.Now.AddDays(1),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = creator.Id
            };

            await dbContext.GameNights.AddAsync(gameNight);
            await dbContext.SaveChangesAsync();

            GameNightGame gameNightGame = new GameNightGame
            {
                GameNightId = gameNight.Id,
                GameId = game.Id
            };

            GameNightSignup signup = new GameNightSignup
            {
                GameNightId = gameNight.Id,
                UserId = guest.Id,
                SignedUpOn = DateTime.Now
            };

            await dbContext.GameNightGames.AddAsync(gameNightGame);
            await dbContext.GameNightSignups.AddAsync(signup);
            await dbContext.SaveChangesAsync();

            bool result = await service.DeleteAsync(gameNight.Id);

            dbContext.ChangeTracker.Clear();

            Assert.True(result);

            Assert.Equal(0, await dbContext.GameNights.CountAsync());
            Assert.Equal(0, await dbContext.GameNightGames.CountAsync());
            Assert.Equal(0, await dbContext.GameNightSignups.CountAsync());

            Assert.Equal(1, await dbContext.Games.CountAsync());
            Assert.Equal(1, await dbContext.Venues.CountAsync());
            Assert.Equal(2, await dbContext.Users.CountAsync());
        }




    }
}