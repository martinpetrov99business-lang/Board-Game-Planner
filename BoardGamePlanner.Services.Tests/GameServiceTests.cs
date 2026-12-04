using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core;
using BoardGamePlanner.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BoardGamePlanner.ViewModels.Games;
using BoardGamePlanner.ViewModels.Shared;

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
        // Tests whether the creator of a game is correctly recognized.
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
        // Tests whether a different user is not recognized as the game creator.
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
        // Tests whether a game associated with a game night is marked as in use.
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
        // Tests whether a game not associated with any game night is marked as unused.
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

        // Tests whether only games with the selected complexity are returned.

        [Fact]
        public async Task GetAllAsync_ShouldFilterGamesByComplexity()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameService service = new GameService(dbContext);

            Game firstGame = new Game
            {
                Title = "Catan",
                Description = "A strategy board game.",
                MinPlayers = 3,
                MaxPlayers = 4,
                PlayTimeMinutes = 90,
                Complexity = Complexity.Medium
            };

            Game secondGame = new Game
            {
                Title = "Chess",
                Description = "A classic strategy board game.",
                MinPlayers = 2,
                MaxPlayers = 2,
                PlayTimeMinutes = 60,
                Complexity = Enum.GetValues<Complexity>()
                    .First(c => c != Complexity.Medium)
            };

            await dbContext.Games.AddRangeAsync(firstGame, secondGame);
            await dbContext.SaveChangesAsync();

            GameQueryModel query = new GameQueryModel
            {
                Complexity = Complexity.Medium
            };

            PagedResult<GameIndexViewModel> result =
                await service.GetAllAsync(query, null);

            Assert.Equal(1, result.TotalCount);
            Assert.Single(result.Items);
            Assert.Equal(firstGame.Id, result.Items[0].Id);
            Assert.Equal(Complexity.Medium, result.Items[0].Complexity);
        }

        // Tests whether title searches return matching games and ignore surrounding spaces.

        [Theory]
        [InlineData("Catan")]
        [InlineData("  Catan  ")]
        public async Task GetAllAsync_ShouldReturnGamesMatchingSearch(
    string search)
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameService service = new GameService(dbContext);

            Game firstGame = new Game
            {
                Title = "Catan",
                Description = "A strategy board game.",
                MinPlayers = 3,
                MaxPlayers = 4,
                PlayTimeMinutes = 90,
                Complexity = Complexity.Medium
            };

            Game secondGame = new Game
            {
                Title = "Catan Junior",
                Description = "A family strategy board game.",
                MinPlayers = 2,
                MaxPlayers = 4,
                PlayTimeMinutes = 30,
                Complexity = Complexity.Medium
            };

            Game thirdGame = new Game
            {
                Title = "Chess",
                Description = "A classic strategy board game.",
                MinPlayers = 2,
                MaxPlayers = 2,
                PlayTimeMinutes = 60,
                Complexity = Complexity.Medium
            };

            await dbContext.Games.AddRangeAsync(
                firstGame, secondGame, thirdGame);

            await dbContext.SaveChangesAsync();

            GameQueryModel query = new GameQueryModel
            {
                Search = search
            };

            PagedResult<GameIndexViewModel> result =
                await service.GetAllAsync(query, null);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count);

            Assert.Contains(result.Items,
                game => game.Id == firstGame.Id);

            Assert.Contains(result.Items,
                game => game.Id == secondGame.Id);

            Assert.DoesNotContain(result.Items,
                game => game.Id == thirdGame.Id);
        }

        // Tests whether games are filtered by player count, including minimum and maximum boundaries.

        [Theory]
        [InlineData(1, 0)]
        [InlineData(2, 1)]
        [InlineData(3, 1)]
        [InlineData(4, 2)]
        [InlineData(5, 1)]
        [InlineData(6, 1)]
        [InlineData(7, 0)]
        public async Task GetAllAsync_ShouldFilterGamesByPlayerCount(
    int players, int expectedCount)
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameService service = new GameService(dbContext);

            Game firstGame = new Game
            {
                Title = "First Board Game",
                Description = "A game used for unit testing.",
                MinPlayers = 2,
                MaxPlayers = 4,
                PlayTimeMinutes = 60,
                Complexity = Complexity.Medium
            };

            Game secondGame = new Game
            {
                Title = "Second Board Game",
                Description = "A game used for unit testing.",
                MinPlayers = 4,
                MaxPlayers = 6,
                PlayTimeMinutes = 90,
                Complexity = Complexity.Medium
            };

            await dbContext.Games.AddRangeAsync(firstGame, secondGame);
            await dbContext.SaveChangesAsync();

            GameQueryModel query = new GameQueryModel
            {
                Players = players
            };

            PagedResult<GameIndexViewModel> result =
                await service.GetAllAsync(query, null);

            Assert.Equal(expectedCount, result.TotalCount);
            Assert.Equal(expectedCount, result.Items.Count);

            Assert.All(result.Items, game =>
            {
                Assert.True(game.MinPlayers <= players);
                Assert.True(game.MaxPlayers >= players);
            });
        }

    }
}