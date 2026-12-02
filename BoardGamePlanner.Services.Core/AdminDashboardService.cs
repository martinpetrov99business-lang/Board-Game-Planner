using BoardGamePlanner.Data;
using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace BoardGamePlanner.Services.Core
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly ApplicationDbContext dbContext;

        public AdminDashboardService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<DashboardViewModel> GetStatisticsAsync()
        {
            return new DashboardViewModel
            {
                UsersCount = await dbContext.Users.CountAsync(),
                GameNightsCount = await dbContext.GameNights.CountAsync(),
                GamesCount = await dbContext.Games.CountAsync(),
                VenuesCount = await dbContext.Venues.CountAsync()
            };
        }
    }
}