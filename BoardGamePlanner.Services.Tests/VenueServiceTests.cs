using BoardGamePlanner.Data;
using BoardGamePlanner.Services.Core;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.ViewModels.Venues;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace BoardGamePlanner.Services.Tests
{
    public class VenueServiceTests
    {
        
        private ApplicationDbContext CreateDbContext()
        {
            DbContextOptions<ApplicationDbContext> options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        // Tests whether a venue is created successfully with the correct details.
        [Fact]
        public async Task CreateAsync_ShouldCreateVenueSuccessfully()
        {
            using ApplicationDbContext dbContext = CreateDbContext();
            VenueService service = new VenueService(dbContext);

            VenueFormViewModel model = new VenueFormViewModel
            {
                Name = "Test Board Game Club",
                Address = "15 Test Street",
                Capacity = 30
            };

            int venueId = await service.CreateAsync(model);
            VenueDetailsViewModel? venue = await service.GetDetailsAsync(venueId);

            Assert.True(venueId > 0);
            Assert.NotNull(venue);
            Assert.Equal(model.Name, venue.Name);
            Assert.Equal(model.Address, venue.Address);
            Assert.Equal(model.Capacity, venue.Capacity);
        }

        // Tests whether creating a venue with an existing name is rejected.
        [Fact]
        public async Task CreateAsync_ShouldRejectDuplicateVenueName()
        {
            using ApplicationDbContext dbContext = CreateDbContext();
            VenueService service = new VenueService(dbContext);

            VenueFormViewModel firstVenue = new VenueFormViewModel
            {
                Name = "Board Game Club",
                Address = "15 Test Street",
                Capacity = 30
            };

            VenueFormViewModel secondVenue = new VenueFormViewModel
            {
                Name = "Board Game Club",
                Address = "25 Test Street",
                Capacity = 50
            };

            await service.CreateAsync(firstVenue);

            int result = await service.CreateAsync(secondVenue);

            Assert.Equal(0, result);
            Assert.Equal(1, await dbContext.Venues.CountAsync());
        }

        // Tests whether a venue that is not used by any game night can be deleted.
        [Fact]
        public async Task DeleteAsync_ShouldDeleteUnusedVenue()
        {
            using ApplicationDbContext dbContext = CreateDbContext();
            VenueService service = new VenueService(dbContext);

            VenueFormViewModel model = new VenueFormViewModel
            {
                Name = "Temporary Board Game Club",
                Address = "20 Test Street",
                Capacity = 40
            };

            int venueId = await service.CreateAsync(model);

            bool result = await service.DeleteAsync(venueId);

            Assert.True(result);
            Assert.Null(await service.GetDetailsAsync(venueId));
            Assert.Equal(0, await dbContext.Venues.CountAsync());
        }

        // Tests whether deleting a venue used by a game night is prevented.
        [Fact]
        public async Task DeleteAsync_ShouldRejectVenueInUse()
        {
            using ApplicationDbContext dbContext = CreateDbContext();
            VenueService service = new VenueService(dbContext);

            VenueFormViewModel model = new VenueFormViewModel
            {
                Name = "Board Game Club",
                Address = "15 Test Street",
                Capacity = 30
            };

            int venueId = await service.CreateAsync(model);

            IdentityUser user = new IdentityUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "testuser"
            };

            await dbContext.Users.AddAsync(user);

            GameNight gameNight = new GameNight
            {
                Title = "Test Game Night",
                Date = DateTime.Now.AddDays(1),
                MaxGuests = 10,
                VenueId = venueId,
                CreatorId = user.Id
            };

            await dbContext.GameNights.AddAsync(gameNight);
            await dbContext.SaveChangesAsync();

            bool result = await service.DeleteAsync(venueId);

            Assert.False(result);
            Assert.NotNull(await service.GetDetailsAsync(venueId));
            Assert.Equal(1, await dbContext.Venues.CountAsync());
            Assert.Equal(1, await dbContext.GameNights.CountAsync());
        }
    }
}