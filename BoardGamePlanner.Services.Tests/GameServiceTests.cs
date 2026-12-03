using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core;
using BoardGamePlanner.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BoardGamePlanner.Services.Tests
{
    public class GameServiceTests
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
        public async Task IsCreatorAsync_ShouldReturnTrueForCreator()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameService service = new GameService(dbContext);

            IdentityUser user = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "testuser"
            };

            await dbContext.Users.AddAsync(user);

            Game game = new Game
            {
                Title = "Test Board Game",
                Description = "A game used for unit testing.",
                MinPlayers = 2,
                MaxPlayers = 4,
                PlayTimeMinutes = 60,
                Complexity = Complexity.Medium,
                CreatorId = user.Id
            };

            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();

            bool result = await service.IsCreatorAsync(game.Id, user.Id);

            Assert.True(result);
        }

        [Fact]
        public async Task IsCreatorAsync_ShouldReturnFalseForDifferentUser()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameService service = new GameService(dbContext);

            IdentityUser creator = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "creator"
            };

            IdentityUser otherUser = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "otheruser"
            };

            await dbContext.Users.AddRangeAsync(creator, otherUser);

            Game game = new Game
            {
                Title = "Test Board Game",
                Description = "A game used for unit testing.",
                MinPlayers = 2,
                MaxPlayers = 4,
                PlayTimeMinutes = 60,
                Complexity = Complexity.Medium,
                CreatorId = creator.Id
            };

            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();

            bool result = await service.IsCreatorAsync(game.Id, otherUser.Id);

            Assert.False(result);
        }

        [Fact]
        public async Task IsInUseAsync_ShouldReturnTrueForGameInUse()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameService service = new GameService(dbContext);

            IdentityUser user = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "testuser"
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

            await dbContext.Users.AddAsync(user);
            await dbContext.Venues.AddAsync(venue);
            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();

            GameNight gameNight = new GameNight
            {
                Title = "Test Game Night",
                Date = DateTime.Now.AddDays(1),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = user.Id
            };

            await dbContext.GameNights.AddAsync(gameNight);
            await dbContext.SaveChangesAsync();

            GameNightGame gameNightGame = new GameNightGame
            {
                GameNightId = gameNight.Id,
                GameId = game.Id
            };

            await dbContext.GameNightGames.AddAsync(gameNightGame);
            await dbContext.SaveChangesAsync();

            bool result = await service.IsInUseAsync(game.Id);

            Assert.True(result);
        }

        [Fact]
        public async Task IsInUseAsync_ShouldReturnFalseForUnusedGame()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameService service = new GameService(dbContext);

            Game game = new Game
            {
                Title = "Test Board Game",
                Description = "A game used for unit testing.",
                MinPlayers = 2,
                MaxPlayers = 4,
                PlayTimeMinutes = 60,
                Complexity = Complexity.Medium
            };

            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();

            bool result = await service.IsInUseAsync(game.Id);

            Assert.False(result);
        }

    }
}