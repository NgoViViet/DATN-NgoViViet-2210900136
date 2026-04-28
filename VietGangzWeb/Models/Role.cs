using System.ComponentModel.DataAnnotations;

namespace VietGangzWeb.Models
{
    public class Role
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên vai trò không được để trống")]
        [MaxLength(50)]
        public string RoleName { get; set; } // Admin, Customer
    }
}