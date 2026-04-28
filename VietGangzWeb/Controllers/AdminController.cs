using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VietGangzWeb.Data;
using VietGangzWeb.Models;

namespace VietGangzWeb.Controllers
{
    // DÒNG QUAN TRỌNG NHẤT: Khai báo Controller này thuộc vùng Admin
    [Area("Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================================
        // TRANG DASHBOARD - THỐNG KÊ DOANH THU
        // ==========================================================

        // Đường dẫn truy cập sẽ là: /Admin hoặc /Admin/Admin/Index
        [Route("Admin")]
        [Route("Admin/Index")]
        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                // Thống kê 4 con số tổng quát (Chỉ tính đơn hàng đã thanh toán Status = 1)
                TotalRevenue = await _context.Orders.Where(o => o.Status == 1).SumAsync(o => o.TotalAmount),
                TotalOrders = await _context.Orders.CountAsync(),
                TotalProducts = await _context.Products.CountAsync(),
                TotalUsers = await _context.Users.CountAsync()
            };

            // Tính toán doanh thu 7 ngày gần nhất để vẽ biểu đồ Chart.js
            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.Now.Date.AddDays(-i);
                model.Labels.Add(date.ToString("dd/MM"));

                var revenue = await _context.Orders
                    .Where(o => o.OrderDate.Date == date && o.Status == 1)
                    .SumAsync(o => o.TotalAmount);

                model.Revenues.Add(revenue);
            }

            return View(model);
        }
    }
}