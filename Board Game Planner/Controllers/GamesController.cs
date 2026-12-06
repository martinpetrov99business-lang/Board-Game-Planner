using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Games;
using Microsoft.AspNetCore.Authorization;
using BoardGamePlanner.Common;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Board_Game_Planner.Controllers
{
    [Authorize]
    public class GamesController : Controller
    {
        private readonly IGameService gameService;
        private readonly IReviewService reviewService;

        public GamesController(
            IGameService gameService,
            IReviewService reviewService)
        {
            this.gameService = gameService;
            this.reviewService = reviewService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] GameQueryModel query)
        {
            GameListViewModel model = new GameListViewModel
            {
                Results = await gameService.GetAllAsync(query, GetUserId()),
                Query = query
            };

            return View(model);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            string? userId = GetUserId();

            GameDetailsViewModel? model =
                await gameService.GetDetailsAsync(id, userId);

            if (model == null)
            {
                return NotFound();
            }

            bool isAdmin = User.IsInRole(RoleConstants.AdminRole);

            model.Reviews = await reviewService.GetForGameAsync(
                id, userId, isAdmin);

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new GameFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GameFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            if (await gameService.TitleExistsAsync(model.Title, 0))
            {
                ModelState.AddModelError(nameof(model.Title),
                    "A game with this title already exists.");

                return View(model);
            }

            int id = await gameService.CreateAsync(model, userId);

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            GameFormViewModel? model = await gameService.GetFormAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            string? userId = GetUserId();

            if (userId == null || !await gameService.IsCreatorAsync(id, userId))
            {
                return Forbid();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GameFormViewModel model)
        {
            if (await gameService.GetFormAsync(model.Id) == null)
            {
                return NotFound();
            }
            string? userId = GetUserId();

            if (userId == null || !await gameService.IsCreatorAsync(model.Id, userId))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await gameService.TitleExistsAsync(model.Title, model.Id))
            {
                ModelState.AddModelError(nameof(model.Title),
                    "A game with this title already exists.");

                return View(model);
            }

            bool updated = await gameService.UpdateAsync(model);

            if (!updated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            string? userId = GetUserId();

            GameDetailsViewModel? model = await gameService.GetDetailsAsync(id, userId);

            if (model == null)
            {
                return NotFound();
            }

            if (userId == null || !await gameService.IsCreatorAsync(id, userId))
            {
                return Forbid();
            }

            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await gameService.GetFormAsync(id) == null)
            {
                return NotFound();
            }
            string? userId = GetUserId();

            if (userId == null || !await gameService.IsCreatorAsync(id, userId))
            {
                return Forbid();
            }

            if (await gameService.IsInUseAsync(id))
            {
                TempData["Error"] = "This game is planned for a game night and cannot be deleted.";

                return RedirectToAction(nameof(Details), new { id });
            }

            bool deleted = await gameService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}