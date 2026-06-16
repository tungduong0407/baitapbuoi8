namespace StudentManagement.Models
{
    public class VnPayQrViewModel
    {
        public string OrderCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string QrImageUrl { get; set; } = string.Empty;
        public string PaymentContent { get; set; } = string.Empty;
        public int ExpireMinutes { get; set; } = 15;
    }
}
