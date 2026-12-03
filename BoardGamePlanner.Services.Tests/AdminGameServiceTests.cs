using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core;
using BoardGamePlanner.ViewModels.Games;
using BoardGamePlanner.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BoardGamePlanner.Services.Tests
{
    public class AdminGameServiceTests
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
        public async Task DeleteAsync_ShouldDeleteUnusedGame()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            AdminGameService service = new AdminGameService(dbContext);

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

            bool result = await service.DeleteAsync(game.Id);

            Assert.True(result);
            Assert.Null(await service.GetFormAsync(game.Id));
            Assert.Equal(0, await dbContext.Games.CountAsync());
        }
        [Fact]
        public async Task DeleteAsync_ShouldRejectGameInUse()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            AdminGameService service = new AdminGameService(dbContext);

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

            bool result = await service.DeleteAsync(game.Id);

            Assert.False(result);
            Assert.NotNull(await service.GetFormAsync(game.Id));
            Assert.Equal(1, await dbContext.Games.CountAsync());
            Assert.Equal(1, await dbContext.GameNights.CountAsync());
            Assert.Equal(1, await dbContext.GameNightGames.CountAsync());
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateGameWithoutChangingCreator()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            AdminGameService service = new AdminGameService(dbContext);

            IdentityUser user = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "testuser"
            };

            await dbContext.Users.AddAsync(user);

            Game game = new Game
            {
                Title = "Original Board Game",
                Description = "Original description.",
                MinPlayers = 2,
                MaxPlayers = 4,
                PlayTimeMinutes = 60,
                Complexity = Complexity.Medium,
                CreatorId = user.Id
            };

            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();

            GameFormViewModel model = new GameFormViewModel
            {
                Id = game.Id,
                Title = "Updated Board Game",
                Description = "Updated description.",
                MinPlayers = 3,
                MaxPlayers = 6,
                PlayTimeMinutes = 90,
                Complexity = Complexity.Medium
            };

            bool result = await service.UpdateAsync(model);

            dbContext.ChangeTracker.Clear();

            Game? updatedGame = await dbContext.Games.FindAsync(game.Id);

            Assert.True(result);
            Assert.NotNull(updatedGame);

            Assert.Equal(model.Title, updatedGame.Title);
            Assert.Equal(model.Description, updatedGame.Description);
            Assert.Equal(model.MinPlayers, updatedGame.MinPlayers);
            Assert.Equal(model.MaxPlayers, updatedGame.MaxPlayers);
            Assert.Equal(model.PlayTimeMinutes, updatedGame.PlayTimeMinutes);
            Assert.Equal(model.Complexity, updatedGame.Complexity);

            Assert.Equal(user.Id, updatedGame.CreatorId);
        }


    }
}