using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Services;

namespace StudentManagement.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IProductService _productService;

        public DashboardController(IProductService productService) => _productService = productService;

        public IActionResult Dashboard()
        {
            var model = _productService.GetDashboardStats();
            ViewBag.WelcomeName = HttpContext.Session.GetString("Username") ?? User.Identity?.Name;
            return View(model);
        }
    }
}
