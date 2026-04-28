using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VietGangzWeb.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string UserName { get; set; } = null!;

        [Required, MaxLength(100), EmailAddress]
        public string Email { get; set; } = null!;

        [Required, MaxLength(500)]
        public string PasswordHash { get; set; } = null!;

        [Required, MaxLength(200)]
        public string FullName { get; set; } = null!;

        [MaxLength(20)]
        public string? PhoneNumber { get; set; } // Dấu ? nghĩa là cho phép null

        [MaxLength(500)]
        public string? Address { get; set; }

        [Required]
        public int RoleId { get; set; } // Mặc định Customer sẽ là Role 2

        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; } = null!;

        public bool IsLocked { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}