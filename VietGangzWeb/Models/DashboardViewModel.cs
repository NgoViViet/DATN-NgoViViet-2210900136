using System.Collections.Generic;

namespace VietGangzWeb.Models
{
    public class DashboardViewModel
    {
        // Các con số thống kê tổng quát
        public decimal TotalRevenue { get; set; } = 0;
        public int TotalOrders { get; set; } = 0;
        public int TotalProducts { get; set; } = 0;
        public int TotalUsers { get; set; } = 0;

        // Dữ liệu phục vụ cho biểu đồ Chart.js
        // Khởi tạo sẵn List trống để tránh lỗi "Null Reference" khi chưa có dữ liệu
        public List<string> Labels { get; set; } = new List<string>();
        public List<decimal> Revenues { get; set; } = new List<decimal>();
    }
}