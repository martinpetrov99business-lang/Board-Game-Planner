using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Games;
using Microsoft.AspNetCore.Mvc;

namespace Board_Game_Planner.Areas.Admin.Controllers
{
    public class GamesController : BaseAdminController
    {
        private readonly IAdminGameService adminGameService;
        private readonly IGameService gameService;
        public GamesController(
        IAdminGameService adminGameService,
        IGameService gameService)
        {
            this.adminGameService = adminGameService;
            this.gameService = gameService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await adminGameService.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            GameFormViewModel? model =
                await adminGameService.GetFormAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GameFormViewModel model)
        {
            if (await adminGameService.GetFormAsync(model.Id) == null)
            {
                return NotFound();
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

            bool updated = await adminGameService.UpdateAsync(model);

            if (!updated)
            {
                TempData["Error"] = "The game could not be updated.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Game updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            GameFormViewModel? model =
                await adminGameService.GetFormAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            if (await adminGameService.IsInUseAsync(id))
            {
                TempData["Error"] =
                    "This game is used in game nights and cannot be deleted.";

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await adminGameService.GetFormAsync(id) == null)
            {
                return NotFound();
            }
            if (await adminGameService.IsInUseAsync(id))
            {
                TempData["Error"] =
                    "This game is used in game nights and cannot be deleted.";

                return RedirectToAction(nameof(Index));
            }

            bool deleted = await adminGameService.DeleteAsync(id);

            if (!deleted)
            {
                TempData["Error"] = "The game could not be deleted.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Game deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}