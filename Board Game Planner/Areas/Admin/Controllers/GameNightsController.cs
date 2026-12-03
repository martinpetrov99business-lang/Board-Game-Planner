using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Board_Game_Planner.Areas.Admin.Controllers
{
    public class GameNightsController : BaseAdminController
    {
        private readonly IAdminGameNightService adminGameNightService;

        public GameNightsController(
            IAdminGameNightService adminGameNightService)
        {
            this.adminGameNightService = adminGameNightService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await adminGameNightService.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            AdminGameNightViewModel? model =
                await adminGameNightService.GetDetailsAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted = await adminGameNightService.DeleteAsync(id);

            if (!deleted)
            {
                TempData["Error"] = "The game night could not be deleted.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Game night deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}