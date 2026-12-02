using BoardGamePlanner.ViewModels.Admin;

namespace BoardGamePlanner.Services.Core.Contracts
{
    public interface IAdminDashboardService
    {
        Task<DashboardViewModel> GetStatisticsAsync();
    }
}