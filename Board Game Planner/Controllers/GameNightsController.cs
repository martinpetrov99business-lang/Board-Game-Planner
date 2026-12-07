using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.GameNights;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Board_Game_Planner.Controllers
{
    [Authorize]
    public class GameNightsController : Controller
    {
        private readonly IGameNightService gameNightService;

        public GameNightsController(IGameNightService gameNightService)
        {
            this.gameNightService = gameNightService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] GameNightQueryModel query)
        {
            GameNightListViewModel model = new GameNightListViewModel
            {
                Results = await gameNightService.GetAllAsync(query, GetUserId()),
                Query = query,
                Venues = await gameNightService.GetVenueOptionsAsync()
            };

            return View(model);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var model = await gameNightService.GetDetailsAsync(id, GetUserId());

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = await gameNightService.GetCreateModelAsync();

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GameNightFormViewModel model)
        {
            if (!await gameNightService.FitsVenueAsync(model.VenueId, model.MaxGuests))
            {
                ModelState.AddModelError(nameof(model.MaxGuests),
                    "Max guests cannot exceed the venue's capacity.");
            }

            List<string> tooBigGames = (await gameNightService
                .GetGamesNeedingMorePlayersAsync(model.SelectedGameIds, model.MaxGuests))
                .ToList();

            if (tooBigGames.Any())
            {
                ModelState.AddModelError(nameof(model.SelectedGameIds),
                    $"These games need more players than the max guests allows: {string.Join(", ", tooBigGames)}.");
            }

            if (!ModelState.IsValid)
            {
                var fresh = await gameNightService.GetCreateModelAsync();
                model.Venues = fresh.Venues;
                model.AvailableGames = fresh.AvailableGames;
                return View(model);
            }

            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            int id = await gameNightService.CreateAsync(model, userId);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            GameNightFormViewModel? model = await gameNightService.GetEditModelAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            string? userId = GetUserId();

            if (userId == null || !await gameNightService.IsCreatorAsync(id, userId))
            {
                return Forbid();
            }

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GameNightFormViewModel model)

        {
            if (await gameNightService.GetDetailsAsync(model.Id, null) == null)
            {
                return NotFound();
            }
            string? userId = GetUserId();

            if (userId == null || !await gameNightService.IsCreatorAsync(model.Id, userId))
            {
                return Forbid();
            }

            if (!await gameNightService.FitsVenueAsync(model.VenueId, model.MaxGuests))
            {
                ModelState.AddModelError(nameof(model.MaxGuests),
                    "Max guests cannot exceed the venue's capacity.");
            }
            List<string> tooBigGames = (await gameNightService
            .GetGamesNeedingMorePlayersAsync(model.SelectedGameIds, model.MaxGuests))
            .ToList();

            if (tooBigGames.Any())
            {
                ModelState.AddModelError(nameof(model.SelectedGameIds),
                    $"These games need more players than the max guests allows: {string.Join(", ", tooBigGames)}.");
            }
            int signedUpCount = await gameNightService.GetSignupCountAsync(model.Id);

            if (model.MaxGuests < signedUpCount)
            {
                ModelState.AddModelError(nameof(model.MaxGuests),
                    $"Max guests cannot be less than the {signedUpCount} people already signed up.");
            }
            if (!ModelState.IsValid)
            {
                var fresh = await gameNightService.GetCreateModelAsync();
                model.Venues = fresh.Venues;
                model.AvailableGames = fresh.AvailableGames;
                return View(model);
            }

            bool updated = await gameNightService.UpdateAsync(model);

            if (!updated)
            {
                TempData["Error"] =
                    "Could not update the game night. Please try again.";

                return RedirectToAction(nameof(Edit), new { id = model.Id });
            }

            return RedirectToAction(nameof(Details), new { id = model.Id });
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            GameNightDetailsViewModel? model = await gameNightService.GetDetailsAsync(id, null);

            if (model == null)
            {
                return NotFound();
            }

            string? userId = GetUserId();

            if (userId == null || !await gameNightService.IsCreatorAsync(id, userId))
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
            if (await gameNightService.GetDetailsAsync(id, null) == null)
            {
                return NotFound();
            }
            string? userId = GetUserId();

            if (userId == null || !await gameNightService.IsCreatorAsync(id, userId))
            {
                return Forbid();
            }

            bool deleted = await gameNightService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
        private bool IsAjax()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(int id, bool fromList = false)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            bool joined = await gameNightService.JoinAsync(id, userId);

            if (IsAjax())
            {
                GameNightDetailsViewModel? model =
                    await gameNightService.GetDetailsAsync(id, userId);

                if (model == null)
                {
                    return NotFound();
                }

                return Json(new
                {
                    success = joined,
                    message = joined
                        ? "You joined this game night."
                        : "Could not join this game night. Please try again.",
                    isJoined = model.IsJoined,
                    signedUpCount = model.SignedUpCount,
                    canJoin = model.Date > DateTime.Now &&
                              model.SignedUpCount < model.MaxGuests
                });
            }

            if (joined)
            {
                TempData["Success"] = "You joined this game night.";
            }
            else
            {
                TempData["Error"] = "Could not join, the game night may be full. Please try again.";
            }

            if (fromList)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Leave(int id, bool fromList = false)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            bool left = await gameNightService.LeaveAsync(id, userId);

            if (IsAjax())
            {
                GameNightDetailsViewModel? model =
                    await gameNightService.GetDetailsAsync(id, userId);

                if (model == null)
                {
                    return NotFound();
                }

                return Json(new
                {
                    success = left,
                    message = left
                        ? "You left this game night."
                        : "You are not signed up for this night.",
                    isJoined = model.IsJoined,
                    signedUpCount = model.SignedUpCount,
                    canJoin = model.Date > DateTime.Now &&
                              model.SignedUpCount < model.MaxGuests
                });
            }

            if (left)
            {
                TempData["Success"] = "You left this game night.";
            }
            else
            {
                TempData["Error"] = "You are not signed up for this night.";
            }

            if (fromList)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
