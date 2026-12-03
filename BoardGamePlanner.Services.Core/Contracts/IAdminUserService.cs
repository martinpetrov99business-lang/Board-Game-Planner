using BoardGamePlanner.ViewModels.Admin;

namespace BoardGamePlanner.Services.Core.Contracts
{
    public interface IAdminUserService
    {
        Task<IEnumerable<AdminUserViewModel>> GetAllAsync();

        Task<string?> PromoteAsync(string userId);

        Task<string?> DemoteAsync(string userId, string currentUserId);
    }
}