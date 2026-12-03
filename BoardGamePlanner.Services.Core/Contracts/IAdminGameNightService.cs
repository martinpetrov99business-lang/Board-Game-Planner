using BoardGamePlanner.ViewModels.Admin;

namespace BoardGamePlanner.Services.Core.Contracts
{
    public interface IAdminGameNightService
    {
        Task<IEnumerable<AdminGameNightViewModel>> GetAllAsync();

        Task<AdminGameNightViewModel?> GetDetailsAsync(int id);

        Task<bool> DeleteAsync(int id);
    }
}