using BoardGamePlanner.ViewModels.Admin;
using BoardGamePlanner.ViewModels.Games;

namespace BoardGamePlanner.Services.Core.Contracts
{
    public interface IAdminGameService
    {
        Task<IEnumerable<AdminGameViewModel>> GetAllAsync();

        Task<GameFormViewModel?> GetFormAsync(int id);

        Task<bool> UpdateAsync(GameFormViewModel model);

        Task<bool> IsInUseAsync(int id);

        Task<bool> DeleteAsync(int id);
    }
}