namespace StudentManagement.Models
{
    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = [];
        public decimal Subtotal => Items.Sum(i => i.LineTotal);
        public decimal ShippingFee => Items.Count > 0 ? 30000m : 0m;
        public decimal Discount { get; set; }
        public decimal Total => Subtotal - Discount + ShippingFee;
        public int TotalBooks => Items.Sum(i => i.Quantity);
        public bool IsEmpty => Items.Count == 0;
    }
}
