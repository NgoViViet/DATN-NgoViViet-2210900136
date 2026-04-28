using System.ComponentModel.DataAnnotations;

namespace VietGangzWeb.Models
{
    public class Partner
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên đối tác không được để trống")]
        [StringLength(150, ErrorMessage = "Tên đối tác không được quá 150 ký tự")]
        [Display(Name = "Tên đối tác")]
        public string Name { get; set; }

        [Display(Name = "Logo đối tác")]
        [StringLength(500)]
        public string? LogoUrl { get; set; }

        [Display(Name = "Link website")]
        [Url(ErrorMessage = "Vui lòng nhập đúng định dạng link (ví dụ: https://vietgangz.com)")]
        [StringLength(500)]
        public string? WebsiteUrl { get; set; }

        [Display(Name = "Thứ tự hiển thị")]
        [Range(0, 1000, ErrorMessage = "Vui lòng nhập số từ 0 đến 1000")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Trạng thái hoạt động")]
        public bool IsActive { get; set; } = true;
    }
}