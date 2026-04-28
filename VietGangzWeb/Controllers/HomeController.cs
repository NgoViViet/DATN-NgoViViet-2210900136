using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using VietGangzWeb.Data;
using VietGangzWeb.Models;

namespace VietGangzWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            ViewBag.Categories = await _context.Categories.Where(c => c.Status == 1).ToListAsync();
            ViewBag.CurrentCategory = categoryId;

            var productsQuery = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Where(p => p.Status == 1)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            var featuredProducts = await productsQuery
                .OrderByDescending(p => p.CreatedAt)
                .Take(8)
                .ToListAsync();

            ViewBag.SaleProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Where(p => p.Status == 1 && p.Discount > 0)
                .OrderByDescending(p => p.Discount)
                .Take(4)
                .ToListAsync();

            return View(featuredProducts);
        }

        public IActionResult About() => View();

        // =================================================================
        // FIX: TRANG TIN TỨC (Đã lấy dữ liệu từ Database)
        // =================================================================
        public async Task<IActionResult> News()
        {
            // Lấy danh sách tin tức: Chỉ lấy tin đang hiện, sắp xếp mới nhất lên đầu
            var newsList = await _context.News
                .Where(n => n.IsActive)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(newsList); // Truyền danh sách newsList qua View
        }

        // Thêm hàm xem chi tiết tin tức nếu ông muốn click vào "Đọc tiếp"
        public async Task<IActionResult> NewsDetail(string slug)
        {
            if (string.IsNullOrEmpty(slug)) return NotFound();

            var news = await _context.News
                .FirstOrDefaultAsync(n => n.Slug == slug && n.IsActive);

            if (news == null) return NotFound();

            return View(news);
        }

        public IActionResult Partner() => View();

        public IActionResult Contact() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(VietGangzWeb.Models.Contact model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.Now;
                model.IsRead = false;
                _context.Contacts.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cảm ơn bạn! Lời nhắn đã được gửi thành công.";
                return RedirectToAction(nameof(Contact));
            }
            return View(model);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int productId, int rating, string comment)
        {
            if (!User.Identity.IsAuthenticated)
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để gửi đánh giá.";
                return RedirectToAction("Details", new { id = productId });
            }
            var review = new Review
            {
                ProductId = productId,
                Rating = rating,
                Comment = comment,
                UserName = User.Identity.Name,
                CreatedAt = DateTime.Now
            };
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = productId });
        }

        public async Task<IActionResult> AllProducts(string searchString, int? categoryId)
        {
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                products = products.Where(p => p.Name.Contains(searchString) || p.Description.Contains(searchString));

            if (categoryId.HasValue)
                products = products.Where(p => p.CategoryId == categoryId.Value);

            ViewBag.Categories = await _context.Categories.Where(c => c.Status == 1).ToListAsync();
            return View(await products.Where(p => p.Status == 1).ToListAsync());
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}