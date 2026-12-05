namespace BoardGamePlanner.ViewModels.Reviews
{
    public class ReviewViewModel
    {
        public int Id { get; set; }

        public string UserName { get; set; } = null!;

        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedOn { get; set; }

        public bool CanDelete { get; set; }
    }
}