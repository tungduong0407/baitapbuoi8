namespace StudentManagement.Models
{
    public enum CartItemType
    {
        Product,
        Book
    }

    public class CartItem
    {
        public string Key => $"{Type}:{ItemId}";

        public CartItemType Type { get; set; }
        public int ItemId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImagePath { get; set; }
        public string CoverGradient { get; set; } = "linear-gradient(135deg, #1e3a8a, #3b82f6)";
        public string CoverIcon { get; set; } = "bi-book-half";

        public decimal LineTotal => Price * Quantity;
    }
}
