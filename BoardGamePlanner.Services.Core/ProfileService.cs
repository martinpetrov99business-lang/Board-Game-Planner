using BoardGamePlanner.Data;
using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Profile;
using Microsoft.EntityFrameworkCore;

namespace BoardGamePlanner.Services.Core
{
    public class ProfileService : IProfileService
    {
        private readonly ApplicationDbContext dbContext;

        public ProfileService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ProfileViewModel> GetProfileAsync(string userId)
        {
            DateTime now = DateTime.Now;

            string userName = await dbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync() ?? "Unknown user";

            List<ProfileGameNightViewModel> createdNights = await dbContext.GameNights
                .AsNoTracking()
                .Where(g => g.CreatorId == userId)
                .OrderByDescending(g => g.Date)
                .Select(g => new ProfileGameNightViewModel
                {
                    Id = g.Id,
                    Title = g.Title,
                    Date = g.Date,
                    VenueName = g.Venue.Name,
                    SignedUpCount = g.Signups.Count,
                    MaxGuests = g.MaxGuests
                })
                .ToListAsync();

            List<ProfileGameNightViewModel> upcomingJoinedNights = await dbContext.GameNightSignups
                .AsNoTracking()
                .Where(s => s.UserId == userId && s.GameNight.Date >= now)
                .OrderBy(s => s.GameNight.Date)
                .Select(s => new ProfileGameNightViewModel
                {
                    Id = s.GameNight.Id,
                    Title = s.GameNight.Title,
                    Date = s.GameNight.Date,
                    VenueName = s.GameNight.Venue.Name,
                    SignedUpCount = s.GameNight.Signups.Count,
                    MaxGuests = s.GameNight.MaxGuests
                })
                .ToListAsync();

            List<ProfileGameNightViewModel> pastJoinedNights = await dbContext.GameNightSignups
                .AsNoTracking()
                .Where(s => s.UserId == userId && s.GameNight.Date < now)
                .OrderByDescending(s => s.GameNight.Date)
                .Select(s => new ProfileGameNightViewModel
                {
                    Id = s.GameNight.Id,
                    Title = s.GameNight.Title,
                    Date = s.GameNight.Date,
                    VenueName = s.GameNight.Venue.Name,
                    SignedUpCount = s.GameNight.Signups.Count,
                    MaxGuests = s.GameNight.MaxGuests
                })
                .ToListAsync();

            List<ProfileReviewViewModel> reviews = await dbContext.GameReviews
                .AsNoTracking()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedOn)
                .Select(r => new ProfileReviewViewModel
                {
                    GameId = r.GameId,
                    GameTitle = r.Game.Title,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedOn = r.CreatedOn
                })
                .ToListAsync();

            return new ProfileViewModel
            {
                UserName = userName,
                CreatedNights = createdNights,
                UpcomingJoinedNights = upcomingJoinedNights,
                PastJoinedNights = pastJoinedNights,
                Reviews = reviews
            };
        }
    }
}