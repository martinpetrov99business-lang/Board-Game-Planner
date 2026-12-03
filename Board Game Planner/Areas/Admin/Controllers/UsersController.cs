using BoardGamePlanner.Services.Core.Contracts;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Board_Game_Planner.Areas.Admin.Controllers
{
    public class UsersController : BaseAdminController
    {
        private readonly IAdminUserService adminUserService;

        public UsersController(IAdminUserService adminUserService)
        {
            this.adminUserService = adminUserService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await adminUserService.GetAllAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Promote(string id)
        {
            string? error = await adminUserService.PromoteAsync(id);

            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Success"] = "User promoted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Demote(string id)
        {
            string? currentUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (currentUserId == null)
            {
                return Forbid();
            }

            string? error = await adminUserService.DemoteAsync(
                id, currentUserId);

            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Success"] = "User demoted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}