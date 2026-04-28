using Microsoft.EntityFrameworkCore;
using VietGangzWeb.Models;

namespace VietGangzWeb.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // --- CÁC BẢNG HỆ THỐNG CŨ ---
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Review> Reviews { get; set; }

        // --- CÁC BẢNG CHỨC NĂNG MỞ RỘNG ---
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<Post> Posts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Cấu hình decimal cho các bảng liên quan đến tiền tệ
            modelBuilder.Entity<Product>().Property(p => p.Price).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<OrderDetail>().Property(od => od.Price).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");

            // 2. Cấu hình quan hệ để SQL Diagram tự vẽ dây nối
            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId);

            // 3. TỰ ĐỘNG TẠO TÀI KHOẢN ADMIN KHI MỚI TẠO DATABASE (SEED DATA)
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1, // ID khởi tạo
                UserName = "admin",
                Email = "admin@vietgangz.com",
                // Mật khẩu là: 123456 (Đã mã hóa BCrypt)
                PasswordHash = "$2a$11$q9hXh3gZ/oYpW1Z.S6SGeO1KkFp9XjX5uY2f8X7vGzE6bH6yG5j6e",
                FullName = "Quản trị viên hệ thống",
                PhoneNumber = "0987654321",
                RoleId = 1, // Giả định Role 1 là Admin
                IsLocked = false,
                CreatedAt = DateTime.Now
            });
        }
    }
}