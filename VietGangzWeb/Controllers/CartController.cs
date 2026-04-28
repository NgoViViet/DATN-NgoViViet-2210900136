using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using VietGangzWeb.Data;
using VietGangzWeb.Models;

namespace VietGangzWeb.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Hàm hỗ trợ: Đọc Giỏ hàng từ Session
        private List<CartItem> GetCartItems()
        {
            var sessionCart = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(sessionCart)) return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(sessionCart);
        }

        // Hàm hỗ trợ: Ghi đè Giỏ hàng vào Session
        private void SaveCartSession(List<CartItem> cart)
        {
            var jsonCart = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("Cart", jsonCart);
        }

        // ==========================================
        // 1. THÊM VÀO GIỎ / MUA NGAY
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity, string actionType)
        {
            // NGĂN CHẶN ADMIN: Không cho Admin mua hàng để tránh loạn dữ liệu
            if (User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Tài khoản Admin chỉ dùng để quản trị, không thể thực hiện chức năng mua hàng.";
                return RedirectToAction("Details", "Home", new { id = productId });
            }

            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();

            // TÍNH TOÁN GIÁ SAU KHI GIẢM (NẾU CÓ)
            decimal finalPrice = product.Price;
            if (product.Discount > 0)
            {
                finalPrice = product.Price * (1 - (decimal)product.Discount / 100);
            }

            var cart = GetCartItems();
            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);

            // Logic xử lý số lượng
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                // Cập nhật lại giá lỡ trường hợp Admin vừa thay đổi % giảm giá
                existingItem.Price = finalPrice;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = finalPrice, // LƯU GIÁ ĐÃ GIẢM
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl ?? ""
                });
            }

            // Lưu lại vào Session
            SaveCartSession(cart);

            // ĐIỀU HƯỚNG: Nếu bấm "MUA NGAY" thì bay thẳng sang trang Thanh toán
            if (actionType == "buy")
            {
                return RedirectToAction("Index", "Checkout");
            }

            // Nếu bấm "Thêm vào giỏ" thì ở lại trang cũ và báo thành công
            TempData["SuccessMessage"] = $"Đã thêm {quantity} sản phẩm '{product.Name}' vào giỏ hàng thành công!";
            return RedirectToAction("Details", "Home", new { id = productId });
        }

        // ==========================================
        // 2. HIỂN THỊ TRANG GIỎ HÀNG
        // ==========================================
        public IActionResult Index()
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.AdminNotice = "Bạn đang đăng nhập với quyền Admin. Chức năng thanh toán sẽ bị khóa.";
            }

            var cart = GetCartItems();
            return View(cart);
        }

        // ==========================================
        // 3. XÓA SẢN PHẨM KHỎI GIỎ
        // ==========================================
        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
                SaveCartSession(cart);
            }
            return RedirectToAction("Index");
        }
    }
}