using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using VietGangzWeb.Models;
using System.Linq; // Bắt buộc có dòng này để dùng .Sum()

namespace VietGangzWeb.ViewComponents
{
    // Đã xóa chữ 's' ở tên class để khớp với thư mục Views/Shared/Components/Cart
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var sessionCart = HttpContext.Session.GetString("Cart");
            int totalItems = 0;

            if (!string.IsNullOrEmpty(sessionCart))
            {
                var cart = JsonSerializer.Deserialize<List<CartItem>>(sessionCart);
                if (cart != null)
                {
                    totalItems = cart.Sum(c => c.Quantity);
                }
            }

            // SỬA DÒNG NÀY: Chỉ để chữ "Default"
            return View("Default", totalItems);
        }
    }
}