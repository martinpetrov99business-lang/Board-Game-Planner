using BoardGamePlanner.Data;
using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace BoardGamePlanner.Services.Core
{
    public class AdminGameNightService : IAdminGameNightService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IGameNightService gameNightService;

        public AdminGameNightService(
            ApplicationDbContext dbContext,
            IGameNightService gameNightService)
        {
            this.dbContext = dbContext;
            this.gameNightService = gameNightService;
        }

        public async Task<IEnumerable<AdminGameNightViewModel>> GetAllAsync()
        {
            return await dbContext.GameNights
                .AsNoTracking()
                .OrderBy(g => g.Date)
                .Select(g => new AdminGameNightViewModel
                {
                    Id = g.Id,
                    Title = g.Title,
                    Date = g.Date,
                    VenueName = g.Venue.Name,
                    CreatorName = g.Creator.UserName ?? "Unknown",
                    SignedUpCount = g.Signups.Count,
                    MaxGuests = g.MaxGuests
                })
                .ToListAsync();
        }

        public async Task<AdminGameNightViewModel?> GetDetailsAsync(int id)
        {
            return await dbContext.GameNights
                .AsNoTracking()
                .Where(g => g.Id == id)
                .Select(g => new AdminGameNightViewModel
                {
                    Id = g.Id,
                    Title = g.Title,
                    Date = g.Date,
                    VenueName = g.Venue.Name,
                    CreatorName = g.Creator.UserName ?? "Unknown",
                    SignedUpCount = g.Signups.Count,
                    MaxGuests = g.MaxGuests
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await gameNightService.DeleteAsync(id);
        }
    }
}