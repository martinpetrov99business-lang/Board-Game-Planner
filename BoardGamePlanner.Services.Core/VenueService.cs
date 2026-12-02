using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Venues;
using Microsoft.EntityFrameworkCore;

namespace BoardGamePlanner.Services.Core
{
    public class VenueService : IVenueService
    {
        private readonly ApplicationDbContext dbContext;

        public VenueService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> CreateAsync(VenueFormViewModel model)
        {
            if (await NameExistsAsync(model.Name, 0))
            {
                return 0;
            }

            Venue venue = new Venue
            {
                Name = model.Name,
                Address = model.Address,
                Capacity = model.Capacity
            };

            await dbContext.Venues.AddAsync(venue);
            await dbContext.SaveChangesAsync();

            return venue.Id;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Venue? venue = await dbContext.Venues
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venue == null)
            {
                return false;
            }

            if (await IsInUseAsync(id))
            {
                return false;
            }

            dbContext.Venues.Remove(venue);
            await dbContext.SaveChangesAsync();

            return true;
        }
        public async Task<bool> NameExistsAsync(string name, int id)
        {
            return await dbContext.Venues
                .AnyAsync(v => v.Name == name && v.Id != id);
        }

        public async Task<bool> CanReduceCapacityAsync(int id, int capacity)
        {
            return !await dbContext.GameNights
                .AnyAsync(g => g.VenueId == id
                    && g.MaxGuests > capacity);
        }

        public async Task<IEnumerable<VenueIndexViewModel>> GetAllAsync()
        {
            DateTime now = DateTime.Now;

            return await dbContext.Venues
                .AsNoTracking()
                .OrderBy(v => v.Name)
                .Select(v => new VenueIndexViewModel
                {
                    Id = v.Id,
                    Name = v.Name,
                    Address = v.Address,
                    Capacity = v.Capacity,
                    UpcomingNightsCount = dbContext.GameNights
                        .Count(g => g.VenueId == v.Id && g.Date >= now)
                })
                .ToListAsync();
        }

        public async Task<VenueDetailsViewModel?> GetDetailsAsync(int id)
        {
            DateTime now = DateTime.Now;

            return await dbContext.Venues
                .AsNoTracking()
                .Where(v => v.Id == id)
                .Select(v => new VenueDetailsViewModel
                {
                    Id = v.Id,
                    Name = v.Name,
                    Address = v.Address,
                    Capacity = v.Capacity,
                    UpcomingNights = dbContext.GameNights
                        .Where(g => g.VenueId == v.Id && g.Date >= now)
                        .OrderBy(g => g.Date)
                        .Select(g => new VenueGameNightViewModel
                        {
                            Id = g.Id,
                            Title = g.Title,
                            Date = g.Date
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<VenueFormViewModel?> GetFormAsync(int id)
        {
            return await dbContext.Venues
                .AsNoTracking()
                .Where(v => v.Id == id)
                .Select(v => new VenueFormViewModel
                {
                    Id = v.Id,
                    Name = v.Name,
                    Address = v.Address,
                    Capacity = v.Capacity
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> IsInUseAsync(int id)
        {
            return await dbContext.GameNights
                .AnyAsync(g => g.VenueId == id);
        }

        public async Task<bool> UpdateAsync(VenueFormViewModel model)
        {
            Venue? venue = await dbContext.Venues
                .FirstOrDefaultAsync(v => v.Id == model.Id);

            if (venue == null)
            {
                return false;
            }

            if (await NameExistsAsync(model.Name, model.Id))
            {
                return false;
            }

            if (!await CanReduceCapacityAsync(model.Id, model.Capacity))
            {
                return false;
            }

            venue.Name = model.Name;
            venue.Address = model.Address;
            venue.Capacity = model.Capacity;

            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}