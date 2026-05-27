using Microsoft.AspNetCore.Mvc;

namespace StudentManagement.Controllers
{
    public class ProductController : Controller
    {
        // /Product/Detail/5
        public IActionResult Detail(int? id)
        {
            if (!id.HasValue)
            {
                return Content("Error: Product ID is required");
            }

            return Content($"Product ID = {id}");
        }

        // /Product/Category?name=Laptop
        public IActionResult Category(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return Content("Error: Category name is required");
            }

            return Content($"Category = {name}");
        }
    }
}