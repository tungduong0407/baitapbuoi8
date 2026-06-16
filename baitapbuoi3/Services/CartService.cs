using System.Text.Json;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class CartService : ICartService
    {
        private const string SessionKey = "ShoppingCart";
        private readonly IHttpContextAccessor _httpContextAccessor;

        private static readonly string[] Gradients =
        [
            "linear-gradient(135deg, #15803d, #eab308)",
            "linear-gradient(135deg, #1e3a8a, #3b82f6)",
            "linear-gradient(135deg, #7c3aed, #f43f5e)",
            "linear-gradient(135deg, #b45309, #f59e0b)"
        ];

        private static readonly string[] Icons =
        [
            "bi-tree",
            "bi-graph-up",
            "bi-heart",
            "bi-book-half"
        ];

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public CartViewModel GetCart()
        {
            var items = GetItems();
            return new CartViewModel { Items = items };
        }

        public void AddProduct(Product product, int quantity = 1)
        {
            var items = GetItems();
            var key = $"{CartItemType.Product}:{product.Id}";
            var existing = items.FirstOrDefault(i => i.Key == key);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                var idx = product.Id % Gradients.Length;
                items.Add(new CartItem
                {
                    Type = CartItemType.Product,
                    ItemId = product.Id,
                    Title = product.Name,
                    Subtitle = product.Category ?? "Sản phẩm",
                    Price = product.Price,
                    Quantity = quantity,
                    ImagePath = product.ImagePath,
                    CoverGradient = Gradients[idx],
                    CoverIcon = Icons[idx]
                });
            }

            SaveItems(items);
        }

        public void AddBook(Book book, int quantity = 1)
        {
            var items = GetItems();
            var key = $"{CartItemType.Book}:{book.Id}";
            var existing = items.FirstOrDefault(i => i.Key == key);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                var idx = book.Id % Gradients.Length;
                items.Add(new CartItem
                {
                    Type = CartItemType.Book,
                    ItemId = book.Id,
                    Title = book.Name,
                    Subtitle = "Thư viện sách",
                    Price = (decimal)book.Price * 1000,
                    Quantity = quantity,
                    ImagePath = book.ImagePath,
                    CoverGradient = Gradients[idx],
                    CoverIcon = Icons[idx]
                });
            }

            SaveItems(items);
        }

        public void UpdateQuantity(string key, int quantity)
        {
            var items = GetItems();
            var item = items.FirstOrDefault(i => i.Key == key);
            if (item == null) return;

            if (quantity <= 0)
                items.Remove(item);
            else
                item.Quantity = quantity;

            SaveItems(items);
        }

        public void RemoveItem(string key)
        {
            var items = GetItems();
            items.RemoveAll(i => i.Key == key);
            SaveItems(items);
        }

        public void Clear() => SaveItems([]);

        public int GetItemCount() => GetItems().Sum(i => i.Quantity);

        private List<CartItem> GetItems()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var json = session?.GetString(SessionKey);
            if (string.IsNullOrEmpty(json))
                return [];

            return JsonSerializer.Deserialize<List<CartItem>>(json) ?? [];
        }

        private void SaveItems(List<CartItem> items)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return;

            session.SetString(SessionKey, JsonSerializer.Serialize(items));
        }
    }
}
