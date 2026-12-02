using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Board_Game_Planner.Areas.Admin.Controllers
{
    public class HomeController : BaseAdminController
    {
        private readonly IAdminDashboardService dashboardService;

        public HomeController(IAdminDashboardService dashboardService)
        {
            this.dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            DashboardViewModel model = await dashboardService.GetStatisticsAsync();

            return View(model);
        }
    }
}