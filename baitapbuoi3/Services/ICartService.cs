using StudentManagement.Models;

namespace StudentManagement.Services
{
    public interface ICartService
    {
        CartViewModel GetCart();
        void AddProduct(Product product, int quantity = 1);
        void AddBook(Book book, int quantity = 1);
        void UpdateQuantity(string key, int quantity);
        void RemoveItem(string key);
        void Clear();
        int GetItemCount();
    }
}
