using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;
using StudentManagement.Services;

namespace StudentManagement.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private const string PendingCheckoutKey = "PendingCheckout";

        private readonly ICartService _cartService;
        private readonly IProductService _productService;
        private readonly IQrPaymentService _qrPaymentService;
        private readonly IWebHostEnvironment _env;

        public CartController(
            ICartService cartService,
            IProductService productService,
            IQrPaymentService qrPaymentService,
            IWebHostEnvironment env)
        {
            _cartService = cartService;
            _productService = productService;
            _qrPaymentService = qrPaymentService;
            _env = env;
        }

        public IActionResult Index()
        {
            var cart = _cartService.GetCart();
            if (cart.IsEmpty)
                return View("Empty");

            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddProduct(int id, int quantity = 1)
        {
            var product = _productService.GetById(id);
            if (product == null) return NotFound();

            _cartService.AddProduct(product, quantity);
            TempData["Success"] = $"Đã thêm \"{product.Name}\" vào giỏ hàng";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddBook(int id, string name, decimal price, string? imagePath, int quantity = 1)
        {
            _cartService.AddBook(new Book { Id = id, Name = name, Price = (double)price, ImagePath = imagePath }, quantity);
            TempData["Success"] = $"Đã thêm \"{name}\" vào giỏ hàng";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(string key, int quantity)
        {
            _cartService.UpdateQuantity(key, quantity);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(string key)
        {
            _cartService.RemoveItem(key);
            TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Checkout()
        {
            var cart = _cartService.GetCart();
            if (cart.IsEmpty)
                return RedirectToAction(nameof(Index));

            var model = new CheckoutViewModel
            {
                Cart = cart,
                FullName = HttpContext.Session.GetString("Username") ?? User.Identity?.Name ?? string.Empty
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            model.Cart = _cartService.GetCart();
            if (model.Cart.IsEmpty)
                return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
                return View(model);

            if (model.PaymentMethod == "vnpay")
            {
                var orderCode = GenerateOrderCode();
                SavePendingCheckout(new PendingCheckout
                {
                    FullName = model.FullName,
                    Phone = model.Phone,
                    Address = model.Address,
                    OrderCode = orderCode,
                    Total = model.Cart.Total,
                    Items = model.Cart.Items
                });

                return RedirectToAction(nameof(QrPayment));
            }

            return CompleteOrder(model.FullName, "COD", model.Cart.Total, model.Cart.Items, GenerateOrderCode());
        }

        public IActionResult QrPayment()
        {
            var pending = GetPendingCheckout();
            if (pending == null)
                return RedirectToAction(nameof(Checkout));

            var model = new VnPayQrViewModel
            {
                OrderCode = pending.OrderCode,
                CustomerName = pending.FullName,
                Total = pending.Total,
                PaymentContent = _qrPaymentService.BuildPaymentContent(
                    pending.OrderCode, pending.Total, pending.FullName),
                QrImageUrl = _qrPaymentService.GenerateVnPayQrUrl(
                    pending.OrderCode, pending.Total, pending.FullName, _env.WebRootPath)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmQrPayment()
        {
            var pending = GetPendingCheckout();
            if (pending == null)
                return RedirectToAction(nameof(Checkout));

            ClearPendingCheckout();
            return CompleteOrder(pending.FullName, "VNPay QR", pending.Total, pending.Items, pending.OrderCode);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelQrPayment()
        {
            ClearPendingCheckout();
            TempData["Error"] = "Đã hủy thanh toán QR. Bạn có thể chọn lại phương thức thanh toán.";
            return RedirectToAction(nameof(Checkout));
        }

        public IActionResult Success()
        {
            var json = TempData["OrderSuccess"] as string;
            if (string.IsNullOrEmpty(json))
                return RedirectToAction(nameof(Index));

            var model = JsonSerializer.Deserialize<OrderSuccessViewModel>(json);
            if (model == null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        private IActionResult CompleteOrder(string customerName, string paymentMethod, decimal total, List<CartItem> items, string orderCode)
        {
            var success = new OrderSuccessViewModel
            {
                OrderCode = orderCode,
                CustomerName = customerName,
                PaymentMethod = paymentMethod,
                Total = total,
                Items = items
            };

            _cartService.Clear();
            TempData["OrderSuccess"] = JsonSerializer.Serialize(success);
            return RedirectToAction(nameof(Success));
        }

        private static string GenerateOrderCode() =>
            $"BKS-{DateTime.Now:yyMMdd}{Random.Shared.Next(1000, 9999)}";

        private void SavePendingCheckout(PendingCheckout pending) =>
            HttpContext.Session.SetString(PendingCheckoutKey, JsonSerializer.Serialize(pending));

        private PendingCheckout? GetPendingCheckout()
        {
            var json = HttpContext.Session.GetString(PendingCheckoutKey);
            if (string.IsNullOrEmpty(json)) return null;
            return JsonSerializer.Deserialize<PendingCheckout>(json);
        }

        private void ClearPendingCheckout() =>
            HttpContext.Session.Remove(PendingCheckoutKey);
    }
}
