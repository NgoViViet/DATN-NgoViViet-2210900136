using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VietGangzWeb.Data;
using VietGangzWeb.Models;

namespace VietGangzWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    // [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // --- 1. DANH SÁCH SẢN PHẨM ---
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .ToListAsync();
            return View(products);
        }

        // --- 2. THÊM SẢN PHẨM (Giao diện) ---
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // --- 3. THÊM SẢN PHẨM (Xử lý lưu dữ liệu & Ảnh) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile imageFile)
        {
            ModelState.Remove("Category");
            ModelState.Remove("ImageUrl");
            ModelState.Remove("Slug");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                    if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

                    string fileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                    string filePath = Path.Combine(uploadDir, fileName);

                    using (var fs = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fs);
                    }
                    product.ImageUrl = "/images/products/" + fileName;
                }
                else
                {
                    product.ImageUrl = "https://via.placeholder.com/500?text=No+Image";
                }

                if (string.IsNullOrEmpty(product.Slug) && !string.IsNullOrEmpty(product.Name))
                {
                    product.Slug = product.Name.ToLower().Replace(" ", "-");
                }

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // ====================================================================
        // --- 4. SỬA SẢN PHẨM (MỚI THÊM VÀO ĐÂY) - GIAO DIỆN ---
        // ====================================================================
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            // Load lại danh sách Danh mục để chọn
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // ====================================================================
        // --- 5. SỬA SẢN PHẨM (MỚI THÊM VÀO ĐÂY) - LƯU DỮ LIỆU ---
        // ====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.Id) return NotFound();

            ModelState.Remove("Category");
            ModelState.Remove("ImageUrl");
            ModelState.Remove("Slug");

            if (ModelState.IsValid)
            {
                try
                {
                    // Lấy sản phẩm cũ từ DB (dùng AsNoTracking để không bị xung đột khi Update)
                    var oldProduct = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

                    // Xử lý nếu người dùng CHỌN ẢNH MỚI
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                        if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

                        // Có ảnh mới -> Xóa ảnh cũ đi cho nhẹ máy chủ
                        if (!string.IsNullOrEmpty(oldProduct.ImageUrl) && !oldProduct.ImageUrl.StartsWith("http"))
                        {
                            string oldPath = Path.Combine(_webHostEnvironment.WebRootPath, oldProduct.ImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                        }

                        // Lưu ảnh mới
                        string fileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                        string filePath = Path.Combine(uploadDir, fileName);

                        using (var fs = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(fs);
                        }
                        product.ImageUrl = "/images/products/" + fileName;
                    }
                    else
                    {
                        // Nếu KHÔNG chọn ảnh mới -> Giữ nguyên link ảnh cũ
                        product.ImageUrl = oldProduct.ImageUrl;
                    }

                    // Cập nhật lại Slug nếu đổi Tên
                    product.Slug = product.Name.ToLower().Replace(" ", "-");

                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }

        // --- 6. XÓA SẢN PHẨM ---
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    string oldPath = Path.Combine(_webHostEnvironment.WebRootPath, product.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}