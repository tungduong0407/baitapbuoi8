using System.Globalization;
using QRCoder;

namespace StudentManagement.Services
{
    public class QrPaymentService : IQrPaymentService
    {
        public string BuildPaymentContent(string orderCode, decimal amount, string customerName)
        {
            var amountStr = ((long)amount).ToString(CultureInfo.InvariantCulture);
            return $"VNPAY|{orderCode}|{amountStr}|VND|{customerName}|Bookstore";
        }

        public string GenerateVnPayQrUrl(string orderCode, decimal amount, string customerName, string webRootPath)
        {
            var content = BuildPaymentContent(orderCode, amount, customerName);

            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(data);
            var bytes = qrCode.GetGraphic(8);

            var folder = Path.Combine(webRootPath, "uploads", "qr");
            Directory.CreateDirectory(folder);

            var safeName = orderCode.Replace("/", "-").Replace("\\", "-");
            var fileName = $"{safeName}.png";
            var filePath = Path.Combine(folder, fileName);
            File.WriteAllBytes(filePath, bytes);

            return $"/uploads/qr/{fileName}";
        }
    }
}
