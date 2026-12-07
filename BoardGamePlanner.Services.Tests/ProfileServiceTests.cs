using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core;
using BoardGamePlanner.ViewModels.Profile;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BoardGamePlanner.Services.Tests
{
    public class ProfileServiceTests
    {
        
        private ApplicationDbContext CreateDbContext()
        {
            DbContextOptions<ApplicationDbContext> options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options;

            return new ApplicationDbContext(options);
        }

        // Tests whether created and joined game nights are correctly separated.
        [Fact]
        public async Task GetProfileAsync_ShouldSeparateCreatedAndJoinedGameNights()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            ProfileService service = new ProfileService(dbContext);

            IdentityUser firstUser = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "firstUser"
            };

            IdentityUser secondUser = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "secondUser"
            };

            Venue venue = new Venue
            {
                Name = "Board Game Club",
                Address = "15 Test Street",
                Capacity = 20
            };

            await dbContext.Users.AddRangeAsync(firstUser, secondUser);
            await dbContext.Venues.AddAsync(venue);
            await dbContext.SaveChangesAsync();

            GameNight createdNight = new GameNight
            {
                Title = "Catan Night",
                Date = DateTime.Now.AddDays(1),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = firstUser.Id
            };

            GameNight joinedNight = new GameNight
            {
                Title = "Chess Night",
                Date = DateTime.Now.AddDays(2),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = secondUser.Id
            };

            await dbContext.GameNights.AddRangeAsync(createdNight, joinedNight);
            await dbContext.SaveChangesAsync();

            GameNightSignup signup = new GameNightSignup
            {
                GameNightId = joinedNight.Id,
                UserId = firstUser.Id,
                SignedUpOn = DateTime.UtcNow
            };

            await dbContext.GameNightSignups.AddAsync(signup);
            await dbContext.SaveChangesAsync();

            ProfileViewModel result = await service.GetProfileAsync(firstUser.Id);

            Assert.Equal(firstUser.UserName, result.UserName);

            ProfileGameNightViewModel created = Assert.Single(result.CreatedNights);
            Assert.Equal(createdNight.Id, created.Id);

            ProfileGameNightViewModel joined = Assert.Single(result.UpcomingJoinedNights);
            Assert.Equal(joinedNight.Id, joined.Id);

            Assert.Empty(result.PastJoinedNights);
        }

        // Tests whether upcoming and past joined game nights are correctly separated.
        [Fact]
        public async Task GetProfileAsync_ShouldSeparateUpcomingAndPastJoinedGameNights()
        {
            using ApplicationDbContext dbContext = CreateDbContext();

            ProfileService service = new ProfileService(dbContext);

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
                Name = "Gaming Club",
                Address = "20 Test Street",
                Capacity = 20
            };

            await dbContext.Users.AddRangeAsync(creator, guest);
            await dbContext.Venues.AddAsync(venue);
            await dbContext.SaveChangesAsync();

            GameNight upcomingNight = new GameNight
            {
                Title = "Catan Night",
                Date = DateTime.Now.AddDays(2),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = creator.Id
            };

            GameNight pastNight = new GameNight
            {
                Title = "Chess Night",
                Date = DateTime.Now.AddDays(-2),
                MaxGuests = 10,
                VenueId = venue.Id,
                CreatorId = creator.Id
            };

            await dbContext.GameNights.AddRangeAsync(upcomingNight, pastNight);
            await dbContext.SaveChangesAsync();

            GameNightSignup upcomingSignup = new GameNightSignup
            {
                GameNightId = upcomingNight.Id,
                UserId = guest.Id,
                SignedUpOn = DateTime.UtcNow.AddDays(-3)
            };

            GameNightSignup pastSignup = new GameNightSignup
            {
                GameNightId = pastNight.Id,
                UserId = guest.Id,
                SignedUpOn = DateTime.UtcNow.AddDays(-5)
            };

            await dbContext.GameNightSignups.AddRangeAsync(upcomingSignup, pastSignup);
            await dbContext.SaveChangesAsync();

            ProfileViewModel result = await service.GetProfileAsync(guest.Id);

            ProfileGameNightViewModel upcoming = Assert.Single(result.UpcomingJoinedNights);
            Assert.Equal(upcomingNight.Id, upcoming.Id);

            ProfileGameNightViewModel past = Assert.Single(result.PastJoinedNights);
            Assert.Equal(pastNight.Id, past.Id);

            Assert.Empty(result.CreatedNights);
        }
    }
}