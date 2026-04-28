using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VietGangzWeb.Data;

namespace VietGangzWeb.Controllers
{
    [Authorize(Roles = "Customer")] // Chỉ khách hàng mới xem được lịch sử của họ
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        public OrderController(ApplicationDbContext context) => _context = context;

        // HIỂN THỊ DANH SÁCH ĐƠN HÀNG
        public async Task<IActionResult> History()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product) // Lấy thêm thông tin sản phẩm để hiện ảnh/tên
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate) // Đơn mới nhất hiện lên đầu
                .ToListAsync();

            return View(orders);
        }
    }
}