using System.ComponentModel.DataAnnotations;

namespace VietGangzWeb.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        [MaxLength(200)]
        public string Slug { get; set; } // Đường dẫn thân thiện SEO

        [MaxLength(500)]
        public string Description { get; set; }

        public int? ParentId { get; set; } // Danh mục cha (có thể null)

        public byte Status { get; set; } = 1; // 1: Hiển thị, 0: Ẩn
    }
}