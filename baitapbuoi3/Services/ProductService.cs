using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IWebHostEnvironment _env;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

        public ProductService(IProductRepository repo, IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
        }

        public IReadOnlyList<Product> GetAll() => _repo.GetAll();

        public Product? GetById(int id) => _repo.GetById(id);

        public (bool Success, string? Error, Product? Product) Create(Product product, IFormFile? image, string? imageUrl = null)
            => Create(product, ToImageList(image), imageUrl);

        public (bool Success, string? Error, Product? Product) Create(Product product, IEnumerable<IFormFile>? images, string? imageUrl = null)
        {
            var (success, error, paths) = ResolveImagePathsInternal(images, imageUrl);
            if (!success) return (false, error, null);

            product.Id = _repo.GetNextId();
            SetProductImages(product, paths);
            _repo.Add(product);

            return (true, null, product);
        }

        public (bool Success, string? Error) Update(Product product, IFormFile? image, string? imageUrl = null)
            => Update(product, ToImageList(image), imageUrl);

        public (bool Success, string? Error) Update(Product product, IEnumerable<IFormFile>? images, string? imageUrl = null)
        {
            var existing = _repo.GetById(product.Id);
            if (existing == null) return (false, "San pham khong ton tai");

            var (success, error, paths) = ResolveImagePathsInternal(images, imageUrl, existing.Images);
            if (!success) return (false, error);

            SetProductImages(product, paths);
            _repo.Update(product);

            return (true, null);
        }

        public (bool Success, string? Error) Delete(int id)
        {
            if (!_repo.Delete(id)) return (false, "San pham khong ton tai");
            return (true, null);
        }

        public string? SaveImage(IFormFile? image, string? existingPath = null)
        {
            var result = ValidateAndSaveImage(image);
            return result.Success ? result.Path : null;
        }

        public string? ResolveImagePath(IFormFile? image, string? imageUrl, string? existingPath = null)
        {
            var existingPaths = string.IsNullOrWhiteSpace(existingPath)
                ? Array.Empty<string>()
                : new[] { existingPath };
            var (success, _, paths) = ResolveImagePathsInternal(ToImageList(image), imageUrl, existingPaths);

            return success ? paths.FirstOrDefault() : existingPath;
        }

        private (bool Success, string? Error, IReadOnlyList<string> Paths) ResolveImagePathsInternal(
            IEnumerable<IFormFile>? images,
            string? imageUrl,
            IReadOnlyList<string>? existingPaths = null)
        {
            var uploadImages = images?.Where(i => i.Length > 0).ToList() ?? new List<IFormFile>();
            if (uploadImages.Count > 0)
                return ValidateAndSaveImages(uploadImages);

            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                var url = imageUrl.Trim();
                if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
                    || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                    return (false, "Link anh phai bat dau bang http:// hoac https://", Array.Empty<string>());

                return (true, null, new[] { url });
            }

            return (true, null, existingPaths ?? Array.Empty<string>());
        }

        private (bool Success, string? Error, string? Path) ValidateAndSaveImage(IFormFile? image)
        {
            if (image == null || image.Length == 0) return (true, null, null);

            var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return (false, "Chi cho phep upload file jpg hoac png", null);

            var uploads = Path.Combine(_env.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(uploads);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var path = Path.Combine(uploads, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            image.CopyTo(stream);

            return (true, null, $"/uploads/products/{fileName}");
        }

        private (bool Success, string? Error, IReadOnlyList<string> Paths) ValidateAndSaveImages(IReadOnlyList<IFormFile> images)
        {
            foreach (var image in images)
            {
                var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(ext))
                    return (false, "Chi cho phep upload file jpg hoac png", Array.Empty<string>());
            }

            var paths = new List<string>();
            foreach (var image in images)
            {
                var result = ValidateAndSaveImage(image);
                if (!result.Success)
                    return (false, result.Error, Array.Empty<string>());

                if (!string.IsNullOrWhiteSpace(result.Path))
                    paths.Add(result.Path);
            }

            return (true, null, paths);
        }

        private static IReadOnlyList<IFormFile> ToImageList(IFormFile? image)
            => image == null ? Array.Empty<IFormFile>() : new[] { image };

        private static void SetProductImages(Product product, IReadOnlyList<string> paths)
        {
            product.ImagePaths = paths.Count == 0 ? null : string.Join(";", paths);
            product.ImagePath = paths.FirstOrDefault();
        }

        public DashboardViewModel GetDashboardStats()
        {
            var products = _repo.GetAll();
            var byCategory = products
                .GroupBy(p => p.Category ?? "Khac")
                .ToList();

            return new DashboardViewModel
            {
                TotalProducts = products.Count,
                TotalUsers = AuthUser.Users.Count,
                TotalRevenue = products.Sum(p => p.Price),
                ChartLabels = products.Take(6).Select(p => p.Name).ToList(),
                ChartRevenues = products.Take(6).Select(p => p.Price).ToList(),
                PieLabels = byCategory.Select(g => g.Key).ToList(),
                PieCounts = byCategory.Select(g => g.Count()).ToList()
            };
        }
    }
}
