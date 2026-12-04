namespace BoardGamePlanner.ViewModels.Shared
{
    public class PagerViewModel
    {
        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public string Controller { get; set; } = null!;

        public string Action { get; set; } = "Index";

        public Dictionary<string, string> RouteValues { get; set; }
            = new Dictionary<string, string>();
    }
}