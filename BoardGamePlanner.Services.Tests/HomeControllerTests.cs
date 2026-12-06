using Board_Game_Planner.Controllers;
using BoardGamePlanner.ViewModels.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace BoardGamePlanner.Services.Tests
{
    public class HomeControllerTests
    {
        // Tests whether a 404 status code returns the custom NotFound view.
        [Fact]
        public void StatusCode_ShouldReturnNotFoundView()
        {
            HomeController controller = new HomeController();

            IActionResult result = controller.StatusCode(404);

            ViewResult viewResult = Assert.IsType<ViewResult>(result);

            Assert.Equal("NotFound", viewResult.ViewName);
        }

        // Tests whether a server error returns the custom ServerError view with a request ID.
        [Fact]
        public void Error_ShouldReturnServerErrorView()
        {
            HomeController controller = new HomeController();

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            IActionResult result = controller.Error();

            ViewResult viewResult = Assert.IsType<ViewResult>(result);

            Assert.Equal("ServerError", viewResult.ViewName);

            ErrorViewModel model =
                Assert.IsType<ErrorViewModel>(viewResult.Model);

            Assert.False(string.IsNullOrEmpty(model.RequestId));
        }
    }
}