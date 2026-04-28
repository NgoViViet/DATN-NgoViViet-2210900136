using System;
using System.ComponentModel.DataAnnotations;

namespace VietGangzWeb.Models
{
    public class News
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề tin tức")]
        [StringLength(250, ErrorMessage = "Tiêu đề không được quá 250 ký tự")]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; }

        [Display(Name = "Đường dẫn SEO (Slug)")]
        public string? Slug { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung tóm tắt")]
        [Display(Name = "Tóm tắt")]
        public string Summary { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung chi tiết")]
        [Display(Name = "Nội dung bài viết")]
        public string Content { get; set; }

        [Display(Name = "Ảnh đại diện")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Ngày đăng")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Hiển thị")]
        public bool IsActive { get; set; } = true;
    }
}