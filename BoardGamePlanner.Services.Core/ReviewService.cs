using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Reviews;
using Microsoft.Data.SqlClient;
using static BoardGamePlanner.Common.ValidationConstants.GameReview;
using Microsoft.EntityFrameworkCore;

namespace BoardGamePlanner.Services.Core
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext dbContext;

        public ReviewService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ReviewListViewModel> GetForGameAsync(
    int gameId, string? userId, bool isAdmin = false)
        {
            IQueryable<GameReview> query = dbContext.GameReviews
                .AsNoTracking()
                .Where(r => r.GameId == gameId);

            double averageRating = await query
                .AverageAsync(r => (double?)r.Rating) ?? 0;

            List<ReviewViewModel> reviews = await query
                .OrderByDescending(r => r.CreatedOn)
                .ThenByDescending(r => r.Id)
                .Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    UserName = r.User.UserName ?? "Unknown user",
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedOn = r.CreatedOn,
                    CanDelete = userId != null &&
                        (r.UserId == userId || isAdmin)
                })
                .ToListAsync();

            bool hasReviewed = userId != null &&
                await query.AnyAsync(r => r.UserId == userId);

            return new ReviewListViewModel
            {
                Reviews = reviews,
                AverageRating = averageRating,
                Count = reviews.Count,
                HasReviewed = hasReviewed
            };
        }

        public async Task<bool> CreateAsync(
    ReviewFormViewModel model, string userId)
        {
            if (model.Rating < RatingMin || model.Rating > RatingMax)
            {
                return false;
            }

            if (model.Comment != null &&
                model.Comment.Length > CommentMaxLength)
            {
                return false;
            }

            bool gameExists = await dbContext.Games
                .AnyAsync(g => g.Id == model.GameId);

            if (!gameExists)
            {
                return false;
            }

            bool alreadyReviewed = await dbContext.GameReviews
                .AnyAsync(r => r.GameId == model.GameId &&
                               r.UserId == userId);

            if (alreadyReviewed)
            {
                return false;
            }

            GameReview review = new GameReview
            {
                GameId = model.GameId,
                UserId = userId,
                Rating = model.Rating,
                Comment = model.Comment?.Trim(),
                CreatedOn = DateTime.UtcNow
            };

            await dbContext.GameReviews.AddAsync(review);

            try
            {
                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when
                (ex.InnerException is SqlException sqlException &&
                (sqlException.Number == 2601 ||
                 sqlException.Number == 2627))
            {
                dbContext.Entry(review).State = EntityState.Detached;
                return false;
            }
        }

        public async Task<bool> DeleteAsync(
    int reviewId, string userId, bool isAdmin)
        {
            GameReview? review = await dbContext.GameReviews
                .FindAsync(reviewId);

            if (review == null)
            {
                return false;
            }

            if (review.UserId != userId && !isAdmin)
            {
                return false;
            }

            dbContext.GameReviews.Remove(review);

            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}