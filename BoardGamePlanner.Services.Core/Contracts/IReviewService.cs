using BoardGamePlanner.ViewModels.Reviews;

namespace BoardGamePlanner.Services.Core.Contracts
{
    public interface IReviewService
    {
        Task<ReviewListViewModel> GetForGameAsync(
            int gameId, string? userId, bool isAdmin = false);

        Task<bool> CreateAsync(
            ReviewFormViewModel model, string userId);

        Task<bool> DeleteAsync(
            int reviewId, string userId, bool isAdmin);
    }
}