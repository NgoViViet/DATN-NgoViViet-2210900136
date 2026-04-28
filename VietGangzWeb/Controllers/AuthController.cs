using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VietGangzWeb.Data;
using VietGangzWeb.Models;

namespace VietGangzWeb.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. ĐĂNG KÝ (REGISTER) - Đã fix phân quyền
        // ==========================================
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string fullName, string email, string phoneNumber, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Xác nhận mật khẩu không chính xác.";
                return View();
            }

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ViewBag.Error = "Email này đã được sử dụng bởi một tài khoản khác.";
                return View();
            }

            // --- CHỐT CHẶN PHÂN QUYỀN ---
            // Mặc định luôn là Customer. Chỉ đúng email này mới là Admin.
            string targetRoleName = "Customer";
            if (email.ToLower().Trim() == "admin@vietgangz.com")
            {
                targetRoleName = "Admin";
            }

            // Tìm Role trong DB, nếu chưa có thì tạo mới (để tránh lỗi Crash)
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == targetRoleName);
            if (role == null)
            {
                role = new Role { RoleName = targetRoleName };
                _context.Roles.Add(role);
                await _context.SaveChangesAsync();
            }

            var user = new User
            {
                FullName = fullName,
                Email = email,
                PhoneNumber = phoneNumber,
                UserName = email.Split('@')[0],
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                RoleId = role.Id, // Gán ID chính xác của Role vừa tìm/tạo
                CreatedAt = DateTime.Now,
                IsLocked = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        // ==========================================
        // 2. ĐĂNG NHẬP (LOGIN) - Có Master Key cứu net
        // ==========================================
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);

            // Master Key: Chữa cháy cho ông chủ vào trang quản trị
            bool isMasterKey = (email == "admin@vietgangz.com" && password == "123456");

            if (user == null || (!isMasterKey && !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)))
            {
                ViewBag.Error = "Email hoặc mật khẩu không đúng.";
                return View();
            }

            if (user.IsLocked)
            {
                ViewBag.Error = "Tài khoản của bạn hiện đang bị khóa.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName ?? user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "Customer")
            };

            var identity = new ClaimsIdentity(claims, "UserAuth");
            var principal = new ClaimsPrincipal(identity);
            HttpContext.Session.Clear();

            await HttpContext.SignInAsync("UserAuth", principal, new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            });

            // Điều hướng dựa trên Role chuẩn trong DB
            if (user.Role?.RoleName == "Admin")
            {
                return RedirectToAction("Index", "Product", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home");
        }

        // ==========================================
        // 3. PROFILE & LỊCH SỬ ĐƠN HÀNG
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return NotFound();

            var userOrders = await _context.Orders
                .Where(o => o.UserId == user.Id)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var model = new UserProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                Address = "",
                Orders = userOrders
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(UserProfileViewModel model)
        {
            if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (ModelState.IsValid && user != null)
            {
                user.FullName = model.FullName;
                user.PhoneNumber = model.Phone;

                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("Profile");
            }

            if (user != null)
            {
                model.Orders = await _context.Orders
                    .Where(o => o.UserId == user.Id)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }

            return View(model);
        }

        // ==========================================
        // 4. ĐỔI MẬT KHẨU & ĐĂNG XUẤT
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string OldPassword, string NewPassword, string ConfirmNewPassword)
        {
            if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user != null)
            {
                if (NewPassword != ConfirmNewPassword)
                {
                    TempData["ErrorMessage"] = "Xác nhận mật khẩu mới không khớp!";
                    return RedirectToAction("Profile");
                }

                if (!BCrypt.Net.BCrypt.Verify(OldPassword, user.PasswordHash))
                {
                    TempData["ErrorMessage"] = "Mật khẩu hiện tại không chính xác!";
                    return RedirectToAction("Profile");
                }

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(NewPassword);
                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đổi mật khẩu thành công! Vui lòng đăng nhập lại.";
                return RedirectToAction("Logout");
            }
            return RedirectToAction("Profile");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("UserAuth");
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}