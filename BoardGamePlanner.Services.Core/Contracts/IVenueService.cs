using BoardGamePlanner.ViewModels.Venues;

namespace BoardGamePlanner.Services.Core.Contracts
{
    public interface IVenueService
    {
        Task<IEnumerable<VenueIndexViewModel>> GetAllAsync();

        Task<VenueDetailsViewModel?> GetDetailsAsync(int id);

        Task<VenueFormViewModel?> GetFormAsync(int id);

        Task<bool> NameExistsAsync(string name, int id);

        Task<bool> CanReduceCapacityAsync(int id, int capacity);

        Task<int> CreateAsync(VenueFormViewModel model);

        Task<bool> UpdateAsync(VenueFormViewModel model);

        Task<bool> IsInUseAsync(int id);

        Task<bool> DeleteAsync(int id);
    }
}