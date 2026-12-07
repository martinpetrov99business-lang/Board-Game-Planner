namespace BoardGamePlanner.ViewModels.Profile
{
    public class ProfileReviewViewModel
    {
        public int GameId { get; set; }

        public string GameTitle { get; set; } = null!;

        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}