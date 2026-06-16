using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
    [AllowAnonymous]
    public class BookController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png" };

        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Name = "Clean Code", Price = 20, ImagePath = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=400&h=500&fit=crop" },
            new Book { Id = 2, Name = "ASP.NET MVC", Price = 15, ImagePath = "https://images.unsplash.com/photo-1512820790803-83ca734da794?w=400&h=500&fit=crop" },
            new Book { Id = 3, Name = "Design Pattern", Price = 25, ImagePath = "https://images.unsplash.com/photo-1524995997947-a1c2e315a42f?w=400&h=500&fit=crop" }
        };

        public BookController(IWebHostEnvironment env)
        {
            _env = env;
        }

        public IActionResult Index()
        {
            return View(_books);
        }

        public IActionResult Detail(int id)
        {
            var book = _books.Find(b => b.Id == id);
            if (book == null) return Content("Book not found");
            return View(book);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Book model, IFormFile? image)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (image != null && image.Length > 0)
            {
                var result = SaveImage(image);
                if (!result.Success)
                {
                    ModelState.AddModelError("ImagePath", result.Error ?? "File anh khong hop le");
                    return View(model);
                }

                model.ImagePath = result.Path;
            }

            model.Id = _books.Max(b => b.Id) + 1;
            _books.Add(model);
            TempData["Success"] = "Thêm sách thành công";
            return RedirectToAction(nameof(Index));
        }

        private (bool Success, string? Error, string? Path) SaveImage(IFormFile image)
        {
            var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(ext))
            {
                return (false, "Chi cho phep upload file jpg hoac png", null);
            }

            var uploads = Path.Combine(_env.WebRootPath, "uploads", "books");
            Directory.CreateDirectory(uploads);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploads, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            image.CopyTo(stream);

            return (true, null, $"/uploads/books/{fileName}");
        }
    }
}
