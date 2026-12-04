namespace BoardGamePlanner.ViewModels.GameNights
{
    public class GameNightQueryModel
    {
        public string? Search { get; set; }

        public int? VenueId { get; set; }

        public bool OnlyUpcoming { get; set; }

        public int Page { get; set; } = 1;
    }
}