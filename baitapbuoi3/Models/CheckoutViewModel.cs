using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên nhận hàng.")]
        [Display(Name = "Họ và Tên")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại rỗng hoặc không đúng định dạng.")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại rỗng hoặc không đúng định dạng.")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ nhận sách.")]
        [Display(Name = "Địa chỉ nhận sách")]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string PaymentMethod { get; set; } = "cod";

        public CartViewModel Cart { get; set; } = new();
    }
}
