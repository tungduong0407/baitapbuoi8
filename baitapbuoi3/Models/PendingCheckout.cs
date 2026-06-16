namespace StudentManagement.Models
{
    public class PendingCheckout
    {
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string OrderCode { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public List<CartItem> Items { get; set; } = [];
    }
}
