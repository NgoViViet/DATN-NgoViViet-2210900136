using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VietGangzWeb.Data;
using VietGangzWeb.Models;

namespace VietGangzWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PartnerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public PartnerController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // 1. DANH SÁCH ĐỐI TÁC
        public async Task<IActionResult> Index()
        {
            return View(await _context.Partners.OrderBy(p => p.DisplayOrder).ToListAsync());
        }

        // 2. THÊM MỚI (GET)
        public IActionResult Create() => View();

        // THÊM MỚI (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Partner partner, IFormFile logoFile)
        {
            if (ModelState.IsValid)
            {
                if (logoFile != null)
                {
                    partner.LogoUrl = await SaveImage(logoFile);
                }
                _context.Partners.Add(partner);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(partner);
        }

        // 3. CHỈNH SỬA (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var partner = await _context.Partners.FindAsync(id);
            if (partner == null) return NotFound();
            return View(partner);
        }

        // CHỈNH SỬA (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Partner partner, IFormFile? logoFile)
        {
            if (id != partner.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var oldPartner = await _context.Partners.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

                    if (logoFile != null)
                    {
                        DeleteImage(oldPartner.LogoUrl);
                        partner.LogoUrl = await SaveImage(logoFile);
                    }
                    else
                    {
                        partner.LogoUrl = oldPartner.LogoUrl;
                    }

                    _context.Update(partner);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Partners.Any(e => e.Id == partner.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(partner);
        }

        // 4. XÓA (POST - Dùng để gọi từ nút bấm ở trang Index)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var partner = await _context.Partners.FindAsync(id);
            if (partner != null)
            {
                DeleteImage(partner.LogoUrl);
                _context.Partners.Remove(partner);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // HÀM HỖ TRỢ XỬ LÝ ẢNH
        // ==========================================
        private async Task<string> SaveImage(IFormFile file)
        {
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string uploadPath = Path.Combine(_hostEnvironment.WebRootPath, "uploads/partners");
            if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

            using (var fileStream = new FileStream(Path.Combine(uploadPath, fileName), FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return "/uploads/partners/" + fileName;
        }

        private void DeleteImage(string? imageUrl)
        {
            if (!string.IsNullOrEmpty(imageUrl))
            {
                var path = Path.Combine(_hostEnvironment.WebRootPath, imageUrl.TrimStart('/'));
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }
        }
    }
}