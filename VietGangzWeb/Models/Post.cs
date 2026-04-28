using System;
using System.ComponentModel.DataAnnotations;

namespace VietGangzWeb.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(250)]
        public string Title { get; set; } // Ví dụ: "Giới thiệu VietGangz"

        [Required]
        public string Content { get; set; } // Nội dung bài viết

        public string? ImageUrl { get; set; }

        [Required]
        public string Type { get; set; } // Phân loại: "About" hoặc "Partner"

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
    }
}