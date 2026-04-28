using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VietGangzWeb.Data;
using VietGangzWeb.Models;
using Microsoft.AspNetCore.Hosting; // Thêm thư viện này để lấy được thư mục wwwroot

namespace VietGangzWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductImageController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env; // Biến môi trường để tìm thư mục wwwroot

        public ProductImageController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env; // Tiêm biến môi trường vào đây
        }

        // 1. GET: Hiển thị giao diện Thư viện ảnh của 1 Sản phẩm cụ thể
        public async Task<IActionResult> Index(int id)
        {
            // id truyền vào đây chính là ProductId
            ViewBag.ProductId = id;

            // Lấy tên sản phẩm hiển thị cho đẹp
            var product = await _context.Products.FindAsync(id);
            ViewBag.ProductName = product?.Name;

            // Lấy danh sách ảnh hiện có của sản phẩm này
            var images = await _context.ProductImages.Where(i => i.ProductId == id).ToListAsync();
            return View(images);
        }

        // 2. POST: Xử lý file ảnh được tải lên từ máy tính
        [HttpPost]
        public async Task<IActionResult> Upload(int productId, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                // Bước A: Tạo tên file ngẫu nhiên để không bị trùng (vd: hinh-ao-1234abc.jpg)
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                // Bước B: Chỉ định đường dẫn lưu file (nằm trong thư mục wwwroot/uploads)
                string uploadFolder = Path.Combine(_env.WebRootPath, "uploads");

                // Nếu dự án chưa có thư mục uploads thì hệ thống tự động tạo mới
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                // Đường dẫn đầy đủ từ ổ cứng đến cái file
                string filePath = Path.Combine(uploadFolder, fileName);

                // Bước C: Copy file từ máy tính của bạn dán vào thư mục của Web
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // Bước D: Lưu đường dẫn file vào Database (Bảng ProductImages)
                var productImage = new ProductImage
                {
                    ProductId = productId,
                    ImageUrl = "/uploads/" + fileName // LƯU Ý Ở ĐÂY
                };

                _context.ProductImages.Add(productImage);
                await _context.SaveChangesAsync();
            }

            // Upload xong thì hệ thống tự động quay lại trang thư viện ảnh của đúng sản phẩm đó
            return RedirectToAction("Index", new { id = productId });
        }
    }
}