using Microsoft.EntityFrameworkCore;
using VietGangzWeb.Data;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CẤU HÌNH DỊCH VỤ (SERVICES) ---

// Kết nối SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();

// Cấu hình Đăng nhập (Authentication)
builder.Services.AddAuthentication("UserAuth")
    .AddCookie("UserAuth", options => {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

// Cấu hình Session (Giỏ hàng)
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// --- 2. CẤU HÌNH PIPELINE (MIDDLEWARE) ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting(); // Bật định tuyến
app.UseSession(); // Bật Session
app.UseAuthentication(); // Xác thực
app.UseAuthorization(); // Phân quyền

// --- 3. CẤU HÌNH ĐỊNH TUYẾN (ROUTING) ---

// Ưu tiên 1: Định tuyến cho Area Admin (Bắt buộc phải nằm TRÊN định tuyến mặc định)
app.MapAreaControllerRoute(
    name: "admin_area",
    areaName: "Admin",
    pattern: "Admin/{controller=Admin}/{action=Index}/{id?}");

// Ưu tiên 2: Định tuyến tổng quát cho các Area khác (nếu có)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Ưu tiên 3: Định tuyến mặc định cho khách hàng (Trang chủ)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();