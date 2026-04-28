using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VietGangzWeb.Data;
using VietGangzWeb.Models;

namespace VietGangzWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. XEM DANH SÁCH TÀI KHOẢN
        // ==========================================
        public async Task<IActionResult> Index()
        {
            // Lấy toàn bộ User kèm theo thông tin Role để hiển thị tên quyền
            var users = await _context.Users
                                      .Include(u => u.Role)
                                      .OrderByDescending(u => u.CreatedAt)
                                      .ToListAsync();

            // Lấy danh sách Roles truyền sang View để nạp vào Dropdown
            ViewBag.Roles = await _context.Roles.ToListAsync();

            return View(users);
        }

        // ==========================================
        // 2. CHỨC NĂNG PHÂN QUYỀN (ĐỔI ROLE)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(int userId, int roleId)
        {
            // Tên tham số 'userId' phải khớp y hệt với 'name="userId"' trong thẻ input ở View
            var user = await _context.Users.FindAsync(userId);

            if (user != null)
            {
                // Logic chống "tự sát": Lấy ID người dùng hiện tại từ Claims
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (user.Id.ToString() == currentUserId)
                {
                    TempData["Error"] = "Ông chủ không thể tự giáng chức chính mình đâu!";
                    return RedirectToAction(nameof(Index));
                }

                user.RoleId = roleId;
                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Đã nâng cấp quyền cho {user.FullName} thành công!";
            }
            else
            {
                TempData["Error"] = "Không tìm thấy tài khoản này trong hệ thống.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 3. CHỨC NĂNG KHÓA / MỞ KHÓA TÀI KHOẢN
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user != null)
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (user.Id.ToString() == currentUserId)
                {
                    TempData["Error"] = "Đừng tự khóa cửa nhốt mình chứ ông chủ!";
                    return RedirectToAction(nameof(Index));
                }

                // Đảo trạng thái Locked
                user.IsLocked = !user.IsLocked;
                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = user.IsLocked
                    ? $"Đã KHÓA tài khoản {user.FullName}!"
                    : $"Đã MỞ KHÓA tài khoản {user.FullName} thành công!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}