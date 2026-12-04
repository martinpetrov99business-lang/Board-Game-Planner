using BoardGamePlanner.Common;
using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core;
using BoardGamePlanner.ViewModels.Games;
using BoardGamePlanner.ViewModels.Shared;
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

        // Tests whether an administrator can successfully delete an unused game.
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

        // Tests whether deleting a game associated with a game night is prevented.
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

        // Tests whether a game's details can be updated without changing its original creator.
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

        // Tests whether games are correctly paginated with the expected ordering, counts and navigation properties.
        [Fact]
        public async Task GetAllAsync_ShouldReturnCorrectPagedGames()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameService service = new GameService(dbContext);

            for (int i = 1; i <= 8; i++)
            {
                Game game = new Game
                {
                    Title = $"Board Game {i}",
                    Description = "A game used for unit testing.",
                    MinPlayers = 2,
                    MaxPlayers = 4,
                    PlayTimeMinutes = 60,
                    Complexity = Complexity.Medium
                };

                await dbContext.Games.AddAsync(game);
            }

            await dbContext.SaveChangesAsync();

            GameQueryModel query = new GameQueryModel
            {
                Page = 1
            };

            PagedResult<GameIndexViewModel> firstPage =
                await service.GetAllAsync(query, null);

            query.Page = 2;

            PagedResult<GameIndexViewModel> secondPage =
                await service.GetAllAsync(query, null);

            Assert.Equal(8, firstPage.TotalCount);
            Assert.Equal(8, secondPage.TotalCount);

            Assert.Equal(6, firstPage.Items.Count);
            Assert.Equal(2, secondPage.Items.Count);

            Assert.Equal(2, firstPage.TotalPages);
            Assert.Equal(2, secondPage.TotalPages);

            Assert.Equal(1, firstPage.Page);
            Assert.Equal(2, secondPage.Page);

            Assert.Equal("Board Game 1", firstPage.Items[0].Title);
            Assert.Equal("Board Game 7", secondPage.Items[0].Title);

            Assert.False(firstPage.HasPrevious);
            Assert.True(firstPage.HasNext);

            Assert.True(secondPage.HasPrevious);
            Assert.False(secondPage.HasNext);
        }



    }
}