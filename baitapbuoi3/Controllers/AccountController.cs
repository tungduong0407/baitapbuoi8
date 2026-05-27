using Microsoft.AspNetCore.Mvc;

namespace StudentManagement.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "123")
            {
                return Content("Login success");
            }

            return Content("Login failed");
        }
    }
}