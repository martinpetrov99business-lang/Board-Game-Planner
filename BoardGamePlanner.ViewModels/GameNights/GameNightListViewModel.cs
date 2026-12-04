using BoardGamePlanner.ViewModels.Shared;

namespace BoardGamePlanner.ViewModels.GameNights
{
    public class GameNightListViewModel
    {
        public PagedResult<GameNightIndexViewModel> Results { get; set; }
            = new PagedResult<GameNightIndexViewModel>();

        public GameNightQueryModel Query { get; set; }
            = new GameNightQueryModel();

        public IEnumerable<VenueOptionViewModel> Venues { get; set; }
            = new List<VenueOptionViewModel>();
    }
}