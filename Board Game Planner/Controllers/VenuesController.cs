using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Venues;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Board_Game_Planner.Controllers
{
    [AllowAnonymous]
    public class VenuesController : Controller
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
        public async Task<IActionResult> Details(int id)
        {
            VenueDetailsViewModel? venue =
                await venueService.GetDetailsAsync(id);

            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }
    }
}