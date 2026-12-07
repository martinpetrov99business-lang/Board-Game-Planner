using BoardGamePlanner.ViewModels.Profile;

namespace BoardGamePlanner.Services.Core.Contracts
{
    public interface IProfileService
    {
        Task<ProfileViewModel> GetProfileAsync(string userId);
    }
}