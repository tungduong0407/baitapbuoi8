using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public interface IProductRepository
    {
        IReadOnlyList<Product> GetAll();
        Product? GetById(int id);
        void Add(Product product);
        void Update(Product product);
        bool Delete(int id);
        int GetNextId();
    }
}
