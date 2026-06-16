using StudentManagement.Models;

namespace StudentManagement.Services
{
    public interface IProductService
    {
        IReadOnlyList<Product> GetAll();
        Product? GetById(int id);
        (bool Success, string? Error, Product? Product) Create(Product product, IFormFile? image, string? imageUrl = null);
        (bool Success, string? Error, Product? Product) Create(Product product, IEnumerable<IFormFile>? images, string? imageUrl = null);
        (bool Success, string? Error) Update(Product product, IFormFile? image, string? imageUrl = null);
        (bool Success, string? Error) Update(Product product, IEnumerable<IFormFile>? images, string? imageUrl = null);
        string? ResolveImagePath(IFormFile? image, string? imageUrl, string? existingPath = null);
        (bool Success, string? Error) Delete(int id);
        DashboardViewModel GetDashboardStats();
        string? SaveImage(IFormFile? image, string? existingPath = null);
    }
}
