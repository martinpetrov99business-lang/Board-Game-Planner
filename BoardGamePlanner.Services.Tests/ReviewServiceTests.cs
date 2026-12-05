using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core;
using BoardGamePlanner.ViewModels.Reviews;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BoardGamePlanner.Services.Tests
{
    public class ReviewServiceTests
    {

       
        private ApplicationDbContext CreateDbContext()
        {
            DbContextOptions<ApplicationDbContext> options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options;

            return new ApplicationDbContext(options);
        }
        // Verifies that a valid review is successfully created and saved.
        [Fact]
        public async Task CreateAsync_ValidReview_ReturnsTrue()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            Game game = new Game
            {
                Title = "Catan",
                Description = "A strategy board game.",
                MinPlayers = 3,
                MaxPlayers = 4,
                PlayTimeMinutes = 60
            };

            IdentityUser user = new IdentityUser
            {
                Id = "user1",
                UserName = "TestUser"
            };

            dbContext.Games.Add(game);
            dbContext.Users.Add(user);

            await dbContext.SaveChangesAsync();

            ReviewService service = new ReviewService(dbContext);

            ReviewFormViewModel model = new ReviewFormViewModel
            {
                GameId = game.Id,
                Rating = 5,
                Comment = "Great board game!"
            };

            bool result = await service.CreateAsync(model, user.Id);

            Assert.True(result);

            GameReview review = await dbContext.GameReviews.SingleAsync();

            Assert.Equal(game.Id, review.GameId);
            Assert.Equal(user.Id, review.UserId);
            Assert.Equal(5, review.Rating);
            Assert.Equal("Great board game!", review.Comment);
        }

        // Verifies that a user cannot submit multiple reviews for the same game.
        [Fact]
        public async Task CreateAsync_DuplicateReview_ReturnsFalse()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            Game game = new Game
            {
                Title = "Chess",
                Description = "A classic strategy game.",
                MinPlayers = 2,
                MaxPlayers = 2,
                PlayTimeMinutes = 30
            };

            IdentityUser user = new IdentityUser
            {
                Id = "user1",
                UserName = "TestUser"
            };

            dbContext.Games.Add(game);
            dbContext.Users.Add(user);

            await dbContext.SaveChangesAsync();

            ReviewService service = new ReviewService(dbContext);

            ReviewFormViewModel model = new ReviewFormViewModel
            {
                GameId = game.Id,
                Rating = 4,
                Comment = "Very good game!"
            };

            bool firstResult = await service.CreateAsync(model, user.Id);
            bool secondResult = await service.CreateAsync(model, user.Id);

            Assert.True(firstResult);
            Assert.False(secondResult);
            Assert.Equal(1, await dbContext.GameReviews.CountAsync());
        }

        // Verifies that a user can delete their own review.
        [Fact]
        public async Task DeleteAsync_ReviewAuthor_ReturnsTrue()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            Game game = new Game
            {
                Title = "Carcassonne",
                Description = "A tile placement board game.",
                MinPlayers = 2,
                MaxPlayers = 5,
                PlayTimeMinutes = 45
            };

            IdentityUser user = new IdentityUser
            {
                Id = "user1",
                UserName = "TestUser"
            };

            dbContext.Games.Add(game);
            dbContext.Users.Add(user);

            await dbContext.SaveChangesAsync();

            GameReview review = new GameReview
            {
                GameId = game.Id,
                UserId = user.Id,
                Rating = 4,
                Comment = "Really enjoyable game!",
                CreatedOn = DateTime.UtcNow
            };

            dbContext.GameReviews.Add(review);

            await dbContext.SaveChangesAsync();

            ReviewService service = new ReviewService(dbContext);

            bool result = await service.DeleteAsync(
                review.Id, user.Id, false);

            Assert.True(result);
            Assert.Empty(await dbContext.GameReviews.ToListAsync());
        }
        // Verifies that an administrator can delete another user's review.
        [Fact]
        public async Task DeleteAsync_AdminUser_ReturnsTrue()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            Game game = new Game
            {
                Title = "Pandemic",
                Description = "A cooperative board game.",
                MinPlayers = 2,
                MaxPlayers = 4,
                PlayTimeMinutes = 45
            };

            IdentityUser user = new IdentityUser
            {
                Id = "user1",
                UserName = "TestUser"
            };

            IdentityUser admin = new IdentityUser
            {
                Id = "admin1",
                UserName = "AdminUser"
            };

            dbContext.Games.Add(game);
            dbContext.Users.AddRange(user, admin);

            await dbContext.SaveChangesAsync();

            GameReview review = new GameReview
            {
                GameId = game.Id,
                UserId = user.Id,
                Rating = 3,
                Comment = "Good cooperative game.",
                CreatedOn = DateTime.UtcNow
            };

            dbContext.GameReviews.Add(review);

            await dbContext.SaveChangesAsync();

            ReviewService service = new ReviewService(dbContext);

            bool result = await service.DeleteAsync(
                review.Id, admin.Id, true);

            Assert.True(result);
            Assert.Empty(await dbContext.GameReviews.ToListAsync());
        }

        // Verifies that a regular user cannot delete another user's review.
        [Fact]
        public async Task DeleteAsync_DifferentUser_ReturnsFalse()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            Game game = new Game
            {
                Title = "Ticket to Ride",
                Description = "A railway strategy board game.",
                MinPlayers = 2,
                MaxPlayers = 5,
                PlayTimeMinutes = 60
            };

            IdentityUser user = new IdentityUser
            {
                Id = "user1",
                UserName = "TestUser"
            };

            dbContext.Games.Add(game);
            dbContext.Users.Add(user);

            await dbContext.SaveChangesAsync();

            GameReview review = new GameReview
            {
                GameId = game.Id,
                UserId = user.Id,
                Rating = 5,
                Comment = "Excellent game!",
                CreatedOn = DateTime.UtcNow
            };

            dbContext.GameReviews.Add(review);

            await dbContext.SaveChangesAsync();

            ReviewService service = new ReviewService(dbContext);

            bool result = await service.DeleteAsync(
                review.Id, "user2", false);

            Assert.False(result);
            Assert.Equal(1, await dbContext.GameReviews.CountAsync());
        }

       
    }
}
