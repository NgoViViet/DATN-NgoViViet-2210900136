using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace VietGangzWeb.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required, MaxLength(500)]
        public string ShippingAddress { get; set; } = null!;

        [Required, MaxLength(20)]
        public string Phone { get; set; } = null!;

        // 0: Chờ xử lý, 1: Đang giao, 2: Đã giao, 3: Hủy
        public byte Status { get; set; } = 0;

        [Required, MaxLength(50)]
        public string PaymentMethod { get; set; } = null!; // COD hoặc BankTransfer

        // QUAN TRỌNG: 0: Chưa thanh toán, 1: Đã thanh toán
        public byte PaymentStatus { get; set; } = 0;

        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}