using System.ComponentModel.DataAnnotations;
using static BoardGamePlanner.Common.ValidationConstants.GameReview;

namespace BoardGamePlanner.ViewModels.Reviews
{
    public class ReviewFormViewModel
    {
        public int GameId { get; set; }

        [Range(RatingMin, RatingMax)]
        public int Rating { get; set; }

        [StringLength(CommentMaxLength)]
        public string? Comment { get; set; }
    }
}