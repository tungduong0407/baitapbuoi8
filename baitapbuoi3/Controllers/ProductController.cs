using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;
using StudentManagement.Services;

namespace StudentManagement.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService) => _productService = productService;

        public IActionResult Index() => View(_productService.GetAll());

        public IActionResult Detail(int? id)
        {
            if (!id.HasValue)
                return Content("Error: Product ID is required");

            var product = _productService.GetById(id.Value);
            if (product == null) return NotFound();
            return View(product);
        }

        [AllowAnonymous]
        public IActionResult Category(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Content("Error: Category name is required");
            return Content($"Category = {name}");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View(new Product());

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product, List<IFormFile>? images, string? imageUrl)
        {
            if (!ModelState.IsValid) return View(product);

            var result = _productService.Create(product, images, imageUrl);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Error ?? "Lỗi tạo sản phẩm");
                return View(product);
            }

            TempData["Success"] = "Thêm sản phẩm thành công";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var product = _productService.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Product product, List<IFormFile>? images, string? imageUrl)
        {
            if (id != product.Id) return NotFound();
            if (!ModelState.IsValid) return View(product);

            var result = _productService.Update(product, images, imageUrl);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Error ?? "Lỗi cập nhật");
                return View(product);
            }

            TempData["Success"] = "Cập nhật sản phẩm thành công";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var product = _productService.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _productService.Delete(id);
            TempData["Success"] = "Xóa sản phẩm thành công";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult AjaxCreate([FromForm] Product product, IFormFile? image)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var result = _productService.Create(product, image);
            if (!result.Success)
                return BadRequest(new { success = false, message = result.Error });

            return Json(new { success = true, product = result.Product });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult AjaxDelete(int id)
        {
            var result = _productService.Delete(id);
            if (!result.Success)
                return NotFound(new { success = false, message = result.Error });
            return Json(new { success = true, id });
        }
    }
}
