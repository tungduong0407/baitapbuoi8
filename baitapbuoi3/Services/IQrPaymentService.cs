namespace StudentManagement.Services
{
    public interface IQrPaymentService
    {
        string GenerateVnPayQrUrl(string orderCode, decimal amount, string customerName, string webRootPath);
        string BuildPaymentContent(string orderCode, decimal amount, string customerName);
    }
}
