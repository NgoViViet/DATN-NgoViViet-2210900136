using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace VietGangzWeb.Models
{
    public class UserProfileViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Địa chỉ Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Display(Name = "Địa chỉ giao hàng")]
        public string Address { get; set; }

        // --- Lịch sử đơn hàng ---
        // Khởi tạo sẵn để tránh lỗi khi View gọi đến mà chưa có dữ liệu
        public List<Order> Orders { get; set; } = new List<Order>();

        // --- Gợi ý thêm: Nếu ông muốn làm đổi mật khẩu ngay tại trang Profile ---
        // [DataType(DataType.Password)]
        // public string? OldPassword { get; set; }

        // [DataType(DataType.Password)]
        // public string? NewPassword { get; set; }
    }
}