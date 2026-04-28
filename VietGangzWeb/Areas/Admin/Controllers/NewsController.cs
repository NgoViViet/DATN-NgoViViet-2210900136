using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VietGangzWeb.Data;
using VietGangzWeb.Models;
using System.Text.RegularExpressions;

namespace VietGangzWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public NewsController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // 1. DANH SÁCH TIN TỨC
        public async Task<IActionResult> Index()
        {
            return View(await _context.News.OrderByDescending(n => n.CreatedAt).ToListAsync());
        }

        // 2. THÊM MỚI (GET)
        public IActionResult Create() => View();

        // THÊM MỚI (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(News news, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    news.ImageUrl = await SaveImage(imageFile);
                }

                if (string.IsNullOrEmpty(news.Slug))
                {
                    news.Slug = GenerateSlug(news.Title);
                }

                _context.Add(news);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(news);
        }

        // 3. CHỈNH SỬA (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var news = await _context.News.FindAsync(id);
            if (news == null) return NotFound();
            return View(news);
        }

        // CHỈNH SỬA (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, News news, IFormFile? imageFile)
        {
            if (id != news.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Lấy dữ liệu cũ từ DB (dùng AsNoTracking để không bị lỗi xung đột ID)
                    var oldNews = await _context.News.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id);

                    if (imageFile != null)
                    {
                        // Xóa ảnh cũ trên ổ cứng
                        DeleteImage(oldNews.ImageUrl);
                        // Lưu ảnh mới
                        news.ImageUrl = await SaveImage(imageFile);
                    }
                    else
                    {
                        // Giữ lại đường dẫn ảnh cũ nếu không up ảnh mới
                        news.ImageUrl = oldNews.ImageUrl;
                    }

                    news.Slug = GenerateSlug(news.Title);
                    _context.Update(news);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.News.Any(e => e.Id == news.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(news);
        }

        // 4. XÓA (GET: Hiển thị trang xác nhận)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var news = await _context.News.FirstOrDefaultAsync(m => m.Id == id);
            if (news == null) return NotFound();
            return View(news);
        }

        // XÓA (POST: Thực hiện xóa)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var news = await _context.News.FindAsync(id);
            if (news != null)
            {
                // Xóa file ảnh trên ổ cứng trước khi xóa bản ghi trong DB
                DeleteImage(news.ImageUrl);
                _context.News.Remove(news);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ==========================================================
        // HÀM HỖ TRỢ (HELPER METHODS)
        // ==========================================================

        // Lưu ảnh vào thư mục wwwroot/uploads/news
        private async Task<string> SaveImage(IFormFile imageFile)
        {
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            string uploadPath = Path.Combine(_hostEnvironment.WebRootPath, "uploads/news");
            if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

            string filePath = Path.Combine(uploadPath, fileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }
            return "/uploads/news/" + fileName;
        }

        // Xóa ảnh khỏi ổ cứng
        private void DeleteImage(string? imageUrl)
        {
            if (!string.IsNullOrEmpty(imageUrl))
            {
                var oldPath = Path.Combine(_hostEnvironment.WebRootPath, imageUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
            }
        }

        // Tạo đường dẫn SEO (Slug)
        private string GenerateSlug(string title)
        {
            string slug = title.ToLower();
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = Regex.Replace(slug, @"\s+", " ").Trim();
            slug = slug.Replace(" ", "-");
            return slug;
        }
    }
}