using Microsoft.EntityFrameworkCore;
using STAJ1.Models;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Veritabaný baðlantýsý
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// MVC hizmetleri
builder.Services.AddControllersWithViews();

// Session ekleme
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Authentication (Kimlik Doðrulama) ekle
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, config =>
    {
        // ?? Giriþ yapýlmamýþsa bu sayfaya yönlendir
        config.LoginPath = "/Giris/Giris";
        // ?? Giriþ yapýlmýþ ancak rol yetkisi yoksa bu sayfaya yönlendir
        config.AccessDeniedPath = "/Giris/YetkisizErisim";
        config.Cookie.HttpOnly = true;
        config.Cookie.IsEssential = true;
    });

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication(); // Kimlik doðrulama bilgisini oku (Cookie)
app.UseAuthorization();  // Okunan bilgiye göre yetki kontrolü yap

// Varsayýlan route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
