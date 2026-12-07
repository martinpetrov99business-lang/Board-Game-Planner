namespace BoardGamePlanner.ViewModels.Profile
{
    public class ProfileViewModel
    {
        public string UserName { get; set; } = null!;

        public IEnumerable<ProfileGameNightViewModel> CreatedNights { get; set; }
            = new List<ProfileGameNightViewModel>();

        public IEnumerable<ProfileGameNightViewModel> UpcomingJoinedNights { get; set; }
            = new List<ProfileGameNightViewModel>();

        public IEnumerable<ProfileGameNightViewModel> PastJoinedNights { get; set; }
            = new List<ProfileGameNightViewModel>();

        public IEnumerable<ProfileReviewViewModel> Reviews { get; set; }
            = new List<ProfileReviewViewModel>();
    }
}