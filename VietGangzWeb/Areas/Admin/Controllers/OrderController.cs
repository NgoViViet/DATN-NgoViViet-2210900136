using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VietGangzWeb.Data;
using VietGangzWeb.Models;

namespace VietGangzWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        public OrderController(ApplicationDbContext context) => _context = context;

        // ==========================================
        // 1. DANH SÁCH TẤT CẢ ĐƠN HÀNG
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(orders);
        }

        // ==========================================
        // 2. CHI TIẾT ĐƠN HÀNG (Kèm danh sách sản phẩm)
        // ==========================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null) return NotFound();
            return View(order);
        }

        // ==========================================
        // 3. XÁC NHẬN ĐƠN HÀNG & TRỪ KHO (Status 0 -> 1)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null || order.Status != 0)
            {
                TempData["Error"] = "Đơn hàng không hợp lệ hoặc đã được xử lý.";
                return RedirectToAction(nameof(Details), new { id = id });
            }

            // Kiểm tra và trừ số lượng trong kho
            foreach (var detail in order.OrderDetails)
            {
                var product = await _context.Products.FindAsync(detail.ProductId);
                if (product != null)
                {
                    if (product.Quantity >= detail.Quantity)
                    {
                        product.Quantity -= detail.Quantity;
                    }
                    else
                    {
                        TempData["Error"] = $"Sản phẩm '{product.Name}' trong kho không đủ (Hiện có: {product.Quantity})!";
                        return RedirectToAction(nameof(Details), new { id = id });
                    }
                }
            }

            // CẬP NHẬT TRẠNG THÁI:
            order.Status = 1;        // Chuyển sang: Đang giao
            order.PaymentStatus = 1; // <--- CẬP NHẬT LUÔN: Đã thanh toán để Dashboard nhảy số tiền

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã xác nhận đơn hàng, trừ kho và cập nhật doanh thu thành công!";
            return RedirectToAction(nameof(Details), new { id = id });
        }

        // ==========================================
        // 4. GIAO HÀNG THÀNH CÔNG (Status 1 -> 2)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null && order.Status == 1)
            {
                order.Status = 2; // Đã giao thành công
                order.PaymentStatus = 1; // Đảm bảo chắc chắn là đã thanh toán
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xác nhận giao hàng thành công! Đơn hàng đã hoàn tất.";
            }
            return RedirectToAction(nameof(Details), new { id = id });
        }

        // ==========================================
        // 5. HỦY ĐƠN HÀNG & HOÀN KHO (Nếu đã trừ kho)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null || order.Status >= 2)
            {
                TempData["Error"] = "Không thể hủy đơn hàng đã hoàn thành hoặc đã hủy trước đó.";
                return RedirectToAction(nameof(Details), new { id = id });
            }

            // Nếu đơn đang giao (đã trừ kho) thì phải cộng lại vào kho
            if (order.Status == 1)
            {
                foreach (var detail in order.OrderDetails)
                {
                    var product = await _context.Products.FindAsync(detail.ProductId);
                    if (product != null) product.Quantity += detail.Quantity;
                }
            }

            order.Status = 3; // Trạng thái: Đã hủy
            order.PaymentStatus = 0; // Nếu hủy thì coi như chưa thu được tiền

            await _context.SaveChangesAsync();
            TempData["Success"] = "Đơn hàng đã được hủy thành công.";
            return RedirectToAction(nameof(Details), new { id = id });
        }
    }
}