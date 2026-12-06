using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Venues;
using Microsoft.AspNetCore.Mvc;

namespace Board_Game_Planner.Areas.Admin.Controllers
{
    public class VenuesController : BaseAdminController
    {
        private readonly IVenueService venueService;

        public VenuesController(IVenueService venueService)
        {
            this.venueService = venueService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<VenueIndexViewModel> venues =
                await venueService.GetAllAsync();

            return View(venues);
        }

        [HttpGet]
        public IActionResult Create()
        {
            VenueFormViewModel model = new VenueFormViewModel();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VenueFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int venueId = await venueService.CreateAsync(model);

            if (venueId == 0)
            {
                ModelState.AddModelError(nameof(model.Name),
                    "A venue with this name already exists.");

                return View(model);
            }

            TempData["Success"] = "Venue created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            VenueFormViewModel? model = await venueService.GetFormAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(VenueFormViewModel model)
        {
            if (await venueService.GetFormAsync(model.Id) == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await venueService.NameExistsAsync(model.Name, model.Id))
            {
                ModelState.AddModelError(nameof(model.Name),
                    "A venue with this name already exists.");
            }

            if (!await venueService.CanReduceCapacityAsync(model.Id, model.Capacity))
            {
                ModelState.AddModelError(nameof(model.Capacity),
                    "Capacity cannot be smaller than the maximum guests of an associated game night.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool updated = await venueService.UpdateAsync(model);

            if (!updated)
            {
                TempData["Error"] = "The venue could not be updated.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Venue updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            VenueFormViewModel? model = await venueService.GetFormAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            if (await venueService.IsInUseAsync(id))
            {
                TempData["Error"] = "Cannot delete a venue that is associated with game nights.";

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await venueService.GetFormAsync(id) == null)
            {
                return NotFound();
            }
            bool deleted = await venueService.DeleteAsync(id);

            if (!deleted)
            {
                TempData["Error"] = "The venue could not be deleted. It may be in use or no longer exist.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Venue deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }

}