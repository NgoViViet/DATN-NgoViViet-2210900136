using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using VietGangzWeb.Data;
using VietGangzWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace VietGangzWeb.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCartItems()
        {
            var sessionCart = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(sessionCart)) return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(sessionCart) ?? new List<CartItem>();
        }

        // ==========================================
        // 1. HIỂN THỊ FORM THANH TOÁN (GET)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Product", new { area = "Admin" });
            }

            var cart = GetCartItems();
            if (cart.Count == 0) return RedirectToAction("Index", "Cart");

            var order = new Order();
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim)) return Challenge();

            var userId = int.Parse(userIdClaim);
            var user = await _context.Users.FindAsync(userId);

            if (user != null)
            {
                order.UserId = user.Id;
                order.Phone = user.PhoneNumber ?? "";
                // Bỏ qua FullName vì Model của bạn chưa cập nhật Migration thành công
            }

            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(c => c.Total);
            return View(order);
        }

        // ==========================================
        // 2. XỬ LÝ CHỐT ĐƠN (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Order order)
        {
            if (User.IsInRole("Admin")) return Forbid();

            var cart = GetCartItems();
            if (cart.Count == 0) return RedirectToAction("Index", "Cart");

            // Loại bỏ kiểm tra các bảng và trường FullName để tránh lỗi Validation
            ModelState.Remove("User");
            ModelState.Remove("OrderDetails");
            ModelState.Remove("FullName");

            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.Now;
                order.TotalAmount = cart.Sum(c => c.Total);
                order.Status = 0;
                order.PaymentStatus = 0;
                order.UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                foreach (var item in cart)
                {
                    var detail = new OrderDetail
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        Size = "M",
                        Color = "Đen"
                    };
                    _context.OrderDetails.Add(detail);
                }
                await _context.SaveChangesAsync();

                // Xóa giỏ hàng
                HttpContext.Session.Remove("Cart");

                // Gửi thông báo thành công về trang chủ
                TempData["OrderSuccess"] = "ĐẶT HÀNG THÀNH CÔNG! VietGangz sẽ sớm liên hệ với bạn.";

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(c => c.Total);
            return View(order);
        }

        // Đã xóa Action Success theo yêu cầu của bạn
    }
}