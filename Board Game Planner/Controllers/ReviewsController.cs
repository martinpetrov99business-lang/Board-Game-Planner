using BoardGamePlanner.Common;
using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Board_Game_Planner.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly IReviewService reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            this.reviewService = reviewService;
        }

        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewFormViewModel model)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid review data.";

                return RedirectToAction("Details", "Games",
                    new { id = model.GameId });
            }

            bool result = await reviewService.CreateAsync(model, userId);

            if (result)
            {
                TempData["Success"] = "Review added successfully.";
            }
            else
            {
                TempData["Error"] = "Could not add review. You may have already reviewed this game.";
            }

            return RedirectToAction("Details", "Games",
                new { id = model.GameId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int gameId)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Forbid();
            }

            bool isAdmin = User.IsInRole(RoleConstants.AdminRole);

            bool result = await reviewService.DeleteAsync(
                id, userId, isAdmin);

            if (result)
            {
                TempData["Success"] = "Review deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Could not delete review.";
            }

            return RedirectToAction("Details", "Games",
                new { id = gameId });
        }

    }
}