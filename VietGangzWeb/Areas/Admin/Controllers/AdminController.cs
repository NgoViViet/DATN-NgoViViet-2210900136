using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VietGangzWeb.Data;
using VietGangzWeb.Models;

namespace VietGangzWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel();

            // 1. TÍNH DOANH THU: Phải dùng 'PaymentStatus == 1' mới đúng với Model Order
            model.TotalRevenue = await _context.Orders
                .Where(o => o.PaymentStatus == 1)
                .SumAsync(o => o.TotalAmount);

            // 2. Đếm số lượng đơn hàng
            model.TotalOrders = await _context.Orders.CountAsync();

            // 3. Đếm số lượng sản phẩm
            model.TotalProducts = await _context.Products.CountAsync();

            // 4. Đếm số lượng khách hàng
            model.TotalUsers = await _context.Users.CountAsync(u => u.RoleId != 1);

            // --- XỬ LÝ BIỂU ĐỒ 7 NGÀY GẦN NHẤT ---
            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.Now.Date.AddDays(-i);
                model.Labels.Add(date.ToString("dd/MM"));

                // Chỗ này cũng phải sửa thành 'PaymentStatus == 1'
                var dailyRevenue = await _context.Orders
                    .Where(o => o.OrderDate.Date == date && o.PaymentStatus == 1)
                    .SumAsync(o => o.TotalAmount);

                model.Revenues.Add(dailyRevenue);
            }

            return View(model);
        }
    }
}