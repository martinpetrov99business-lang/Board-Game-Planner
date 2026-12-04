using BoardGamePlanner.Common;

namespace BoardGamePlanner.ViewModels.Games
{
    public class GameQueryModel
    {
        public string? Search { get; set; }

        public Complexity? Complexity { get; set; }

        public int? Players { get; set; }

        public int Page { get; set; } = 1;
    }
}