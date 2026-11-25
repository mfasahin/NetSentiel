using Microsoft.AspNetCore.Identity;
using NetSentiel.Infrastructure;
using NetSentiel.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// 1) Veritabanı (Infrastructure katmanındaki kayıt metodu)
builder.Services.AddInfrastructure(builder.Configuration);

// 2) Kayıt/giriş sistemi (Identity), verileri AppDbContext'e yazar
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    // Şimdilik false: e-posta gönderimi yazana kadar kayıt olunca direkt giriş yapılabilsin.
    // E-posta doğrulamayı ilerleyen aşamada true yapacağız.
    options.SignIn.RequireConfirmedAccount = false;
})
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // "Kimsin?" (UseAuthorization'dan ÖNCE olmalı)
app.UseAuthorization();  // "Buna iznin var mı?"

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages() // Identity'nin hazır Register/Login sayfaları için
    .WithStaticAssets();

app.Run();