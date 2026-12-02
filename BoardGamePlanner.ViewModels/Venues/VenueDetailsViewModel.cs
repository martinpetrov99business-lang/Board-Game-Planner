namespace BoardGamePlanner.ViewModels.Venues
{
    public class VenueDetailsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Address { get; set; } = null!;

        public int Capacity { get; set; }

        public IEnumerable<VenueGameNightViewModel> UpcomingNights { get; set; }
            = new List<VenueGameNightViewModel>();
    }
}