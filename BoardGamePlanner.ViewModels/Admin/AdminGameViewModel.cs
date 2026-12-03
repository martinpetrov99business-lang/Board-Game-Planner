using BoardGamePlanner.Common;

namespace BoardGamePlanner.ViewModels.Admin
{
    public class AdminGameViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? CreatorName { get; set; }

        public int MinPlayers { get; set; }

        public int MaxPlayers { get; set; }

        public Complexity Complexity { get; set; }

        public int UsedInNightsCount { get; set; }
    }
}