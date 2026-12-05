namespace BoardGamePlanner.ViewModels.Reviews
{
    public class ReviewListViewModel
    {
        public IEnumerable<ReviewViewModel> Reviews { get; set; } = new List<ReviewViewModel>();

        public double AverageRating { get; set; }

        public int Count { get; set; }

        public bool HasReviewed { get; set; }
    }
}