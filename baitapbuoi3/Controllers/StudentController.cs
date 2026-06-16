using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
    [AllowAnonymous]
    public class StudentController : Controller
    {
        public IActionResult Info()
        {
            ViewBag.Name = "Nguyễn Văn A";
            ViewData["Age"] = 20;

            var model = new StudentModel
            {
                Major = "CNTT"
            };

            return View(model);
        }
    }
}