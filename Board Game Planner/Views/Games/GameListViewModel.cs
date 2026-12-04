using BoardGamePlanner.ViewModels.Shared;

namespace BoardGamePlanner.ViewModels.Games
{
    public class GameListViewModel
    {
        public PagedResult<GameIndexViewModel> Results { get; set; }
            = new PagedResult<GameIndexViewModel>();

        public GameQueryModel Query { get; set; }
            = new GameQueryModel();
    }
}