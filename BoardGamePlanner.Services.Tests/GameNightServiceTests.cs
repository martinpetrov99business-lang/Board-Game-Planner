using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core;
using BoardGamePlanner.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BoardGamePlanner.ViewModels.GameNights;
using BoardGamePlanner.ViewModels.Shared;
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
        // Tests whether deleting a game night removes its game links and signups while preserving related games, venues and users.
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

        // Tests whether searching by title returns only matching game nights.
        [Fact]
        public async Task GetAllAsync_ShouldReturnGameNightsMatchingSearch()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameNightService service = new GameNightService(dbContext);

            IdentityUser creator = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "creator"
            };

            Venue venue = new Venue
            {
                Name = "Test Venue",
                Address = "15 Test Street",
                Capacity = 20
            };

            await dbContext.Users.AddAsync(creator);
            await dbContext.Venues.AddAsync(venue);
            await dbContext.SaveChangesAsync();

            GameNight firstNight = new GameNight
            {
                Title = "Catan Night",
                Date = DateTime.Now.AddDays(1),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = creator.Id
            };

            GameNight secondNight = new GameNight
            {
                Title = "Catan Tournament",
                Date = DateTime.Now.AddDays(2),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = creator.Id
            };

            GameNight thirdNight = new GameNight
            {
                Title = "Chess Night",
                Date = DateTime.Now.AddDays(3),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = creator.Id
            };

            await dbContext.GameNights.AddRangeAsync(
                firstNight, secondNight, thirdNight);

            await dbContext.SaveChangesAsync();

            GameNightQueryModel query = new GameNightQueryModel
            {
                Search = "Catan"
            };

            PagedResult<GameNightIndexViewModel> result =
                await service.GetAllAsync(query, null);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count);

            Assert.All(result.Items,
                gameNight => Assert.Contains("Catan", gameNight.Title));

            Assert.DoesNotContain(result.Items,
                gameNight => gameNight.Title == "Chess Night");
        }

        // Tests whether filtering by venue returns only game nights at the selected venue.
        [Fact]
        public async Task GetAllAsync_ShouldFilterGameNightsByVenue()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameNightService service = new GameNightService(dbContext);

            IdentityUser creator = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "creator"
            };

            Venue firstVenue = new Venue
            {
                Name = "Board Game Club",
                Address = "15 Test Street",
                Capacity = 20
            };

            Venue secondVenue = new Venue
            {
                Name = "Gaming Cafe",
                Address = "25 Test Street",
                Capacity = 30
            };

            await dbContext.Users.AddAsync(creator);
            await dbContext.Venues.AddRangeAsync(firstVenue, secondVenue);
            await dbContext.SaveChangesAsync();

            GameNight firstNight = new GameNight
            {
                Title = "Catan Night",
                Date = DateTime.Now.AddDays(1),
                MaxGuests = 10,
                VenueId = firstVenue.Id,
                CreatorId = creator.Id
            };

            GameNight secondNight = new GameNight
            {
                Title = "Chess Night",
                Date = DateTime.Now.AddDays(2),
                MaxGuests = 10,
                VenueId = secondVenue.Id,
                CreatorId = creator.Id
            };

            await dbContext.GameNights.AddRangeAsync(firstNight, secondNight);
            await dbContext.SaveChangesAsync();

            GameNightQueryModel query = new GameNightQueryModel
            {
                VenueId = firstVenue.Id
            };

            PagedResult<GameNightIndexViewModel> result =
                await service.GetAllAsync(query, null);

            Assert.Equal(1, result.TotalCount);
            Assert.Single(result.Items);
            Assert.Equal(firstNight.Id, result.Items[0].Id);
            Assert.Equal(firstVenue.Name, result.Items[0].VenueName);
        }

        // Tests whether the upcoming filter excludes past game nights.
        [Fact]
        public async Task GetAllAsync_ShouldReturnOnlyUpcomingGameNights()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameNightService service = new GameNightService(dbContext);

            IdentityUser creator = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "creator"
            };

            Venue venue = new Venue
            {
                Name = "Test Venue",
                Address = "15 Test Street",
                Capacity = 20
            };

            await dbContext.Users.AddAsync(creator);
            await dbContext.Venues.AddAsync(venue);
            await dbContext.SaveChangesAsync();

            GameNight pastNight = new GameNight
            {
                Title = "Past Game Night",
                Date = DateTime.Now.AddDays(-2),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = creator.Id
            };

            GameNight upcomingNight = new GameNight
            {
                Title = "Upcoming Game Night",
                Date = DateTime.Now.AddDays(2),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = creator.Id
            };

            await dbContext.GameNights.AddRangeAsync(pastNight, upcomingNight);
            await dbContext.SaveChangesAsync();

            GameNightQueryModel query = new GameNightQueryModel
            {
                OnlyUpcoming = true
            };

            PagedResult<GameNightIndexViewModel> result =
                await service.GetAllAsync(query, null);

            Assert.Equal(1, result.TotalCount);
            Assert.Single(result.Items);
            Assert.Equal(upcomingNight.Id, result.Items[0].Id);

            Assert.DoesNotContain(result.Items,
                gameNight => gameNight.Id == pastNight.Id);
        }


        // Tests whether invalid page numbers are clamped to the first or last available page.
        [Theory]
        [InlineData(0, 1)]
        [InlineData(-5, 1)]
        [InlineData(99, 2)]
        public async Task GetAllAsync_ShouldClampInvalidPageNumbers(
    int requestedPage, int expectedPage)
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            GameNightService service = new GameNightService(dbContext);

            IdentityUser creator = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "creator"
            };

            Venue venue = new Venue
            {
                Name = "Test Venue",
                Address = "15 Test Street",
                Capacity = 20
            };

            await dbContext.Users.AddAsync(creator);
            await dbContext.Venues.AddAsync(venue);
            await dbContext.SaveChangesAsync();

            DateTime date = DateTime.Now;

            for (int i = 1; i <= 8; i++)
            {
                GameNight gameNight = new GameNight
                {
                    Title = $"Game Night {i}",
                    Date = date.AddDays(i),
                    MaxGuests = 10,
                    VenueId = venue.Id,
                    CreatorId = creator.Id
                };

                await dbContext.GameNights.AddAsync(gameNight);
            }

            await dbContext.SaveChangesAsync();

            GameNightQueryModel query = new GameNightQueryModel
            {
                Page = requestedPage
            };

            PagedResult<GameNightIndexViewModel> result =
                await service.GetAllAsync(query, null);

            Assert.Equal(expectedPage, result.Page);
            Assert.Equal(8, result.TotalCount);
            Assert.Equal(2, result.TotalPages);
            Assert.NotEmpty(result.Items);
        }

        // Tests whether a user can successfully join an upcoming game night with available spots.
        [Fact]
        public async Task JoinAsync_ShouldAllowUserToJoinGameNight()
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
                Name = "Board Game Club",
                Address = "15 Test Street",
                Capacity = 20
            };

            await dbContext.Users.AddRangeAsync(creator, guest);
            await dbContext.Venues.AddAsync(venue);
            await dbContext.SaveChangesAsync();

            GameNight gameNight = new GameNight
            {
                Title = "Catan Night",
                Date = DateTime.Now.AddDays(1),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = creator.Id
            };

            await dbContext.GameNights.AddAsync(gameNight);
            await dbContext.SaveChangesAsync();

            bool result = await service.JoinAsync(gameNight.Id, guest.Id);

            Assert.True(result);

            GameNightSignup signup =
                await dbContext.GameNightSignups.SingleAsync();

            Assert.Equal(gameNight.Id, signup.GameNightId);
            Assert.Equal(guest.Id, signup.UserId);
        }

    }
}