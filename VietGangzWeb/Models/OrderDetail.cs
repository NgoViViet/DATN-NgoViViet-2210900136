using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VietGangzWeb.Models
{
    public class OrderDetail
    {
        // BẮT BUỘC PHẢI CÓ DÒNG NÀY: Khóa chính (ID) cho từng dòng chi tiết
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; } = null!;

        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } // Giá chốt tại thời điểm mua

        [MaxLength(20)]
        public string? Size { get; set; }

        [MaxLength(50)]
        public string? Color { get; set; }
    }
}