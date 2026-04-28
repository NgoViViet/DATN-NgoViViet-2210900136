using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VietGangzWeb.Models
{
    public class ProductImage
    {
        [Key]
        public int Id { get; set; }

        // Khóa ngoại liên kết với bảng Sản phẩm
        public int ProductId { get; set; }

        [Required]
        public string ImageUrl { get; set; } // Cột này sẽ lưu đường dẫn ảnh, VD: /uploads/anh-ao-thun.jpg

        // Mối quan hệ: Một hình ảnh thuộc về một Sản phẩm
        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}