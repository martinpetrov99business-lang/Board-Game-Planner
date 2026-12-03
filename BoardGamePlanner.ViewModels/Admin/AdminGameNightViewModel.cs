namespace BoardGamePlanner.ViewModels.Admin
{
    public class AdminGameNightViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public DateTime Date { get; set; }

        public string VenueName { get; set; } = null!;

        public string CreatorName { get; set; } = null!;

        public int SignedUpCount { get; set; }

        public int MaxGuests { get; set; }
    }
}