namespace StudentManagement.Models
{
    public class OrderSuccessViewModel
    {
        public string OrderCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public List<CartItem> Items { get; set; } = [];
    }
}
