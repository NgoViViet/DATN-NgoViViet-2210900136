using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VietGangzWeb.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; } // Số sao từ 1 đến 5

        [Required(ErrorMessage = "Vui lòng nhập nội dung đánh giá")]
        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Kết nối với Sản phẩm
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        // Kết nối với Người dùng (Dùng Identity)
        public string? UserId { get; set; }
        public string? UserName { get; set; } // Lưu tên để hiển thị cho nhanh
    }
}