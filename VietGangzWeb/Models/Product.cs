using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VietGangzWeb.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        [MaxLength(200)]
        public string Slug { get; set; }

        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldPrice { get; set; }

        // --- PHẦN CHIẾT KHẤU / GIẢM GIÁ ---
        [Range(0, 100, ErrorMessage = "Giảm giá phải từ 0% đến 100%")]
        public int Discount { get; set; } = 0;
        // ---------------------------------

        public int Quantity { get; set; } = 0;

        public string? ImageUrl { get; set; }

        [NotMapped]
        public IFormFile? ImageUpload { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        public byte Status { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<ProductImage>? ProductImages { get; set; }

        // ==========================================================
        // THÊM DÒNG NÀY ĐỂ KẾT NỐI VỚI BẢNG REVIEW (ĐÁNH GIÁ)
        // Giúp fix lỗi CS1061: 'Product' does not contain a definition for 'Reviews'
        // ==========================================================
        public virtual ICollection<Review>? Reviews { get; set; } = new List<Review>();
    }
}