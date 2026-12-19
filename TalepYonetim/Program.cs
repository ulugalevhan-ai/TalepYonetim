using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using TalepYonetim.Data;
using TalepYonetim.Models;

var builder = WebApplication.CreateBuilder(args);

// 1) Veritabanı: bağlantı bilgisi appsettings.json'daki "TalepYonetimDB" satırından okunur.
builder.Services.AddDbContext<TalepYonetimContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TalepYonetimDB")));

// 2) Authentication (kimlik doğrulama): giriş yapan kullanıcı bir çerez (cookie) ile hatırlanır.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Hesap/Giris";                   // Giriş yapmamış kullanıcı buraya yönlendirilir
        options.LogoutPath = "/Hesap/Cikis";
        options.AccessDeniedPath = "/Hesap/ErisimEngellendi"; // Rolü yetmeyen kullanıcı buraya yönlendirilir
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3) Uygulama ilk açıldığında örnek kullanıcıları ekle (şifreler hash'lenerek kaydedilir).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TalepYonetimContext>();
    DbSeeder.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Sıra önemli: önce "kimsin?" (Authentication), sonra "yetkin var mı?" (Authorization)
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
