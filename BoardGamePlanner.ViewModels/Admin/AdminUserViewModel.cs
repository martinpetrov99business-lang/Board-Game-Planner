namespace BoardGamePlanner.ViewModels.Admin
{
    public class AdminUserViewModel
    {
        public string Id { get; set; } = null!;

        public string Email { get; set; } = null!;

        public IEnumerable<string> Roles { get; set; }
            = new List<string>();

        public bool IsAdmin { get; set; }
    }
}