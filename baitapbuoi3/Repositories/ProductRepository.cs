using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private static readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop Dell", Price = 899, Category = "Laptop", ImagePath = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=400&h=300&fit=crop" },
            new Product { Id = 2, Name = "iPhone 15", Price = 999, Category = "Phone", ImagePath = "https://images.unsplash.com/photo-1695048133142-ffc1cccb5f92?w=400&h=300&fit=crop" },
            new Product { Id = 3, Name = "Tai nghe Sony", Price = 149, Category = "Accessory", ImagePath = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400&h=300&fit=crop" },
            new Product { Id = 4, Name = "Bàn phím cơ", Price = 79, Category = "Accessory", ImagePath = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=400&h=300&fit=crop" },
            new Product { Id = 5, Name = "MacBook Air", Price = 1199, Category = "Laptop", ImagePath = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=400&h=300&fit=crop" }
        };

        private static int _nextId = 6;
        private static readonly object _lock = new();

        public IReadOnlyList<Product> GetAll()
        {
            lock (_lock) return _products.OrderBy(p => p.Id).ToList();
        }

        public Product? GetById(int id)
        {
            lock (_lock) return _products.FirstOrDefault(p => p.Id == id);
        }

        public void Add(Product product)
        {
            lock (_lock) _products.Add(product);
        }

        public void Update(Product product)
        {
            lock (_lock)
            {
                var index = _products.FindIndex(p => p.Id == product.Id);
                if (index >= 0) _products[index] = product;
            }
        }

        public bool Delete(int id)
        {
            lock (_lock)
            {
                var item = _products.FirstOrDefault(p => p.Id == id);
                if (item == null) return false;
                _products.Remove(item);
                return true;
            }
        }

        public int GetNextId()
        {
            lock (_lock) return _nextId++;
        }
    }
}
